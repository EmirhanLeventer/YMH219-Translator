namespace Translator;

/// <summary>
/// Ana pencere: dil seçimi, çevrilecek metin ve çeviri sonucu.
/// </summary>
public partial class MainForm : Form
{
    private const int MaxTextLength = 500;

    public MainForm()
    {
        InitializeComponent();

        cmbSource.Items.AddRange(Language.All);
        cmbTarget.Items.AddRange(Language.All);
        cmbSource.SelectedIndex = 0;   // Türkçe
        cmbTarget.SelectedIndex = 1;   // İngilizce

        txtSource.MaxLength = MaxTextLength;
        UpdateCharCount();
    }

    private void btnTranslate_Click(object? sender, EventArgs e)
    {
        ShowStatus("Çeviri servisi henüz eklenmedi.", false);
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
        lblCharCount.Text = $"{txtSource.TextLength} / {MaxTextLength}";
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }
}
