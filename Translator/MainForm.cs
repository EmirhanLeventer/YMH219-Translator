namespace Translator;

/// <summary>
/// Ana pencere: dil seçimi, çevrilecek metin ve çeviri sonucu.
/// </summary>
public partial class MainForm : Form
{
    private readonly TranslationService _service = new TranslationService();

    public MainForm()
    {
        InitializeComponent();

        cmbSource.Items.AddRange(Language.All);
        cmbTarget.Items.AddRange(Language.All);
        cmbSource.SelectedIndex = 0;   // Türkçe
        cmbTarget.SelectedIndex = 1;   // İngilizce

        txtSource.MaxLength = TranslationService.MaxTextLength;
        UpdateCharCount();
    }

    /// <summary>
    /// async olduğu için çeviri beklenirken pencere donmaz (taşınabilir, yazı yazılabilir).
    /// </summary>
    private async void btnTranslate_Click(object? sender, EventArgs e)
    {
        var source = (Language)cmbSource.SelectedItem!;
        var target = (Language)cmbTarget.SelectedItem!;

        btnTranslate.Enabled = false;   // cevap gelene kadar ikinci kez basılmasın
        txtResult.Clear();
        ShowStatus($"Çevriliyor ({source.Name} → {target.Name})...", false);

        try
        {
            string translation = await _service.TranslateAsync(txtSource.Text, source, target);
            txtResult.Text = translation;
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

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtSource.Clear();
        txtResult.Clear();
        txtSource.Focus();
        ShowStatus("Hazır.", false);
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
