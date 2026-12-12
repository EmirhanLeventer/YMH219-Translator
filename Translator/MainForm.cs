namespace Translator;

/// <summary>
/// Ana pencere: solda dil seçimi, çevrilecek metin ve çeviri; sağda çeviri geçmişi.
/// </summary>
public partial class MainForm : Form
{
    private readonly TranslationService _service = new TranslationService();
    private readonly SpeechService _speech = new SpeechService();

    // Bu oturumda yapılan başarılı çeviriler
    private readonly List<TranslationRecord> _history = new List<TranslationRecord>();

    // Ekrandaki çevirinin dili (sonradan hedef dil kutusu değiştirilse bile doğru sesle okunsun diye)
    private Language? _resultLanguage;

    public MainForm()
    {
        InitializeComponent();

        cmbSource.Items.AddRange(Language.All);
        cmbTarget.Items.AddRange(Language.All);
        cmbSource.SelectedIndex = 0;   // Türkçe
        cmbTarget.SelectedIndex = 1;   // İngilizce

        txtSource.MaxLength = TranslationService.MaxTextLength;
        UpdateCharCount();

        FormClosed += (s, e) => _speech.Dispose();
    }

    /// <summary>
    /// async olduğu için çeviri beklenirken pencere donmaz (taşınabilir, yazı yazılabilir).
    /// </summary>
    private async void btnTranslate_Click(object? sender, EventArgs e)
    {
        var source = (Language)cmbSource.SelectedItem!;
        var target = (Language)cmbTarget.SelectedItem!;

        btnTranslate.Enabled = false;   // cevap gelene kadar ikinci kez basılmasın
        ClearResult();
        ShowStatus($"Çevriliyor ({source.Name} → {target.Name})...", false);

        try
        {
            string translation = await _service.TranslateAsync(txtSource.Text, source, target);
            txtResult.Text = translation;
            _resultLanguage = target;
            AddToHistory(new TranslationRecord(txtSource.Text.Trim(), translation, source, target));
            ShowStatus("Çeviri tamamlandı.", false);
        }
        catch (TranslationException ex)
        {
            // Uygulama kapanmaz; ne olduğu kullanıcıya anlatılır
            ShowStatus("Hata: " + ex.Message.Split('\n')[0], true);
            MessageBox.Show(this, ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnTranslate.Enabled = true;
        }
    }

    /// <summary>Ekrandaki çeviriyi, çevirinin dilindeki bir sesle okur.</summary>
    private void btnSpeak_Click(object? sender, EventArgs e)
    {
        if (txtResult.TextLength == 0 || _resultLanguage == null)
        {
            ShowStatus("Okunacak bir çeviri yok. Önce çeviri yapın.", true);
            return;
        }

        try
        {
            _speech.Speak(txtResult.Text, _resultLanguage);
            ShowStatus($"Sesli okunuyor ({_resultLanguage.Name})...", false);
        }
        catch (TranslationException ex)
        {
            ShowStatus("Hata: " + ex.Message.Split('\n')[0], true);
            MessageBox.Show(this, ex.Message, "Sesli okuma yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _speech.Stop();
        txtSource.Clear();
        ClearResult();
        txtSource.Focus();
        ShowStatus("Hazır.", false);
    }

    /// <summary>Kaynak ve hedef dili yer değiştirir; çeviri varsa onu yeni kaynak metin yapar.</summary>
    private void btnSwap_Click(object? sender, EventArgs e)
    {
        int sourceIndex = cmbSource.SelectedIndex;
        cmbSource.SelectedIndex = cmbTarget.SelectedIndex;
        cmbTarget.SelectedIndex = sourceIndex;

        if (txtResult.TextLength > 0)
        {
            txtSource.Text = txtResult.Text;
            ClearResult();
        }
    }

    private void btnSaveHistory_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog();
        dialog.Title = "Çeviri geçmişini kaydet";
        dialog.Filter = "Metin dosyası (*.txt)|*.txt";
        dialog.FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            HistoryFileWriter.Save(dialog.FileName, _history);
            ShowStatus($"{_history.Count} çeviri kaydedildi: {dialog.FileName}", false);
        }
        catch (TranslationException ex)
        {
            ShowStatus("Hata: geçmiş kaydedilemedi.", true);
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Geçmişten bir satır seçilince o çeviri tekrar ekrana getirilir.</summary>
    private void lvHistory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lvHistory.SelectedItems.Count == 0)
            return;

        var record = (TranslationRecord)lvHistory.SelectedItems[0].Tag!;
        cmbSource.SelectedItem = record.Source;
        cmbTarget.SelectedItem = record.Target;
        txtSource.Text = record.SourceText;
        txtResult.Text = record.TranslatedText;
        _resultLanguage = record.Target;
    }

    private void AddToHistory(TranslationRecord record)
    {
        _history.Add(record);

        var item = new ListViewItem(record.Time.ToString("HH:mm"));
        item.SubItems.Add($"{record.Source.Code} → {record.Target.Code}");
        item.SubItems.Add(record.SourceText);
        item.SubItems.Add(record.TranslatedText);
        item.ToolTipText = record.SourceText + "\n→ " + record.TranslatedText;   // uzun metinler sütuna sığmıyor
        item.Tag = record;
        lvHistory.Items.Add(item);
        item.EnsureVisible();

        btnSaveHistory.Enabled = true;
    }

    private void ClearResult()
    {
        txtResult.Clear();
        _resultLanguage = null;
    }

    private void txtSource_TextChanged(object? sender, EventArgs e)
    {
        UpdateCharCount();
    }

    private void UpdateCharCount()
    {
        lblCharCount.Text = $"{txtSource.TextLength} / {TranslationService.MaxTextLength}";
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }
}
