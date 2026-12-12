namespace Translator;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblSource = new Label();
        cmbSource = new ComboBox();
        lblTarget = new Label();
        cmbTarget = new ComboBox();
        lblSourceText = new Label();
        txtSource = new TextBox();
        lblCharCount = new Label();
        btnTranslate = new Button();
        btnClear = new Button();
        lblResultText = new Label();
        txtResult = new TextBox();
        lblStatus = new Label();
        btnSwap = new Button();
        grpHistory = new GroupBox();
        lvHistory = new ListView();
        colTime = new ColumnHeader();
        colLanguages = new ColumnHeader();
        colText = new ColumnHeader();
        colTranslation = new ColumnHeader();
        btnSaveHistory = new Button();
        btnSpeak = new Button();
        grpHistory.SuspendLayout();
        SuspendLayout();
        //
        // lblSource
        //
        lblSource.AutoSize = true;
        lblSource.Location = new Point(12, 15);
        lblSource.Name = "lblSource";
        lblSource.Size = new Size(70, 15);
        lblSource.TabIndex = 0;
        lblSource.Text = "Kaynak dil:";
        //
        // cmbSource
        //
        cmbSource.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSource.Location = new Point(88, 12);
        cmbSource.Name = "cmbSource";
        cmbSource.Size = new Size(140, 23);
        cmbSource.TabIndex = 1;
        //
        // lblTarget
        //
        lblTarget.AutoSize = true;
        lblTarget.Location = new Point(290, 15);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new Size(62, 15);
        lblTarget.TabIndex = 2;
        lblTarget.Text = "Hedef dil:";
        //
        // cmbTarget
        //
        cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTarget.Location = new Point(358, 12);
        cmbTarget.Name = "cmbTarget";
        cmbTarget.Size = new Size(140, 23);
        cmbTarget.TabIndex = 3;
        //
        // lblSourceText
        //
        lblSourceText.AutoSize = true;
        lblSourceText.Location = new Point(12, 50);
        lblSourceText.Name = "lblSourceText";
        lblSourceText.Size = new Size(100, 15);
        lblSourceText.TabIndex = 4;
        lblSourceText.Text = "Çevrilecek metin:";
        //
        // txtSource
        //
        txtSource.Font = new Font("Segoe UI", 11F);
        txtSource.Location = new Point(12, 70);
        txtSource.Multiline = true;
        txtSource.Name = "txtSource";
        txtSource.ScrollBars = ScrollBars.Vertical;
        txtSource.Size = new Size(486, 150);
        txtSource.TabIndex = 5;
        txtSource.TextChanged += txtSource_TextChanged;
        //
        // lblCharCount
        //
        lblCharCount.ForeColor = Color.DimGray;
        lblCharCount.Location = new Point(398, 223);
        lblCharCount.Name = "lblCharCount";
        lblCharCount.Size = new Size(100, 18);
        lblCharCount.TabIndex = 6;
        lblCharCount.Text = "0 / 500";
        lblCharCount.TextAlign = ContentAlignment.TopRight;
        //
        // btnTranslate
        //
        btnTranslate.Location = new Point(12, 244);
        btnTranslate.Name = "btnTranslate";
        btnTranslate.Size = new Size(110, 32);
        btnTranslate.TabIndex = 7;
        btnTranslate.Text = "Çevir";
        btnTranslate.UseVisualStyleBackColor = true;
        btnTranslate.Click += btnTranslate_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(128, 244);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 32);
        btnClear.TabIndex = 8;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // lblResultText
        //
        lblResultText.AutoSize = true;
        lblResultText.Location = new Point(12, 290);
        lblResultText.Name = "lblResultText";
        lblResultText.Size = new Size(41, 15);
        lblResultText.TabIndex = 9;
        lblResultText.Text = "Çeviri:";
        //
        // txtResult
        //
        txtResult.BackColor = SystemColors.Window;
        txtResult.Font = new Font("Segoe UI", 11F);
        txtResult.Location = new Point(12, 310);
        txtResult.Multiline = true;
        txtResult.Name = "txtResult";
        txtResult.ReadOnly = true;
        txtResult.ScrollBars = ScrollBars.Vertical;
        txtResult.Size = new Size(486, 150);
        txtResult.TabIndex = 10;
        //
        // lblStatus
        //
        lblStatus.BorderStyle = BorderStyle.Fixed3D;
        lblStatus.Location = new Point(12, 470);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(486, 22);
        lblStatus.TabIndex = 11;
        lblStatus.Text = "Hazır.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnSwap
        //
        btnSwap.Location = new Point(236, 11);
        btnSwap.Name = "btnSwap";
        btnSwap.Size = new Size(44, 25);
        btnSwap.TabIndex = 12;
        btnSwap.Text = "⇄";
        btnSwap.UseVisualStyleBackColor = true;
        btnSwap.Click += btnSwap_Click;
        //
        // grpHistory
        //
        grpHistory.Controls.Add(lvHistory);
        grpHistory.Controls.Add(btnSaveHistory);
        grpHistory.Location = new Point(514, 8);
        grpHistory.Name = "grpHistory";
        grpHistory.Size = new Size(374, 484);
        grpHistory.TabIndex = 13;
        grpHistory.TabStop = false;
        grpHistory.Text = "Çeviri Geçmişi";
        //
        // lvHistory
        //
        lvHistory.Columns.AddRange(new ColumnHeader[] { colTime, colLanguages, colText, colTranslation });
        lvHistory.FullRowSelect = true;
        lvHistory.GridLines = true;
        lvHistory.Location = new Point(10, 22);
        lvHistory.MultiSelect = false;
        lvHistory.Name = "lvHistory";
        lvHistory.ShowItemToolTips = true;
        lvHistory.Size = new Size(354, 414);
        lvHistory.TabIndex = 0;
        lvHistory.UseCompatibleStateImageBehavior = false;
        lvHistory.View = View.Details;
        lvHistory.SelectedIndexChanged += lvHistory_SelectedIndexChanged;
        //
        // colTime
        //
        colTime.Text = "Saat";
        colTime.Width = 45;
        //
        // colLanguages
        //
        colLanguages.Text = "Diller";
        colLanguages.Width = 60;
        //
        // colText
        //
        colText.Text = "Metin";
        colText.Width = 115;
        //
        // colTranslation
        //
        colTranslation.Text = "Çeviri";
        colTranslation.Width = 115;
        //
        // btnSaveHistory
        //
        btnSaveHistory.Enabled = false;
        btnSaveHistory.Location = new Point(10, 444);
        btnSaveHistory.Name = "btnSaveHistory";
        btnSaveHistory.Size = new Size(150, 30);
        btnSaveHistory.TabIndex = 1;
        btnSaveHistory.Text = "Geçmişi Kaydet...";
        btnSaveHistory.UseVisualStyleBackColor = true;
        btnSaveHistory.Click += btnSaveHistory_Click;
        //
        // btnSpeak
        //
        btnSpeak.Location = new Point(388, 283);
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(110, 25);
        btnSpeak.TabIndex = 14;
        btnSpeak.Text = "Sesli Oku";
        btnSpeak.UseVisualStyleBackColor = true;
        btnSpeak.Click += btnSpeak_Click;
        //
        // MainForm
        //
        AcceptButton = btnTranslate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 504);
        Controls.Add(lblSource);
        Controls.Add(cmbSource);
        Controls.Add(lblTarget);
        Controls.Add(cmbTarget);
        Controls.Add(lblSourceText);
        Controls.Add(txtSource);
        Controls.Add(lblCharCount);
        Controls.Add(btnTranslate);
        Controls.Add(btnClear);
        Controls.Add(lblResultText);
        Controls.Add(txtResult);
        Controls.Add(lblStatus);
        Controls.Add(btnSwap);
        Controls.Add(grpHistory);
        Controls.Add(btnSpeak);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çeviri Uygulaması";
        grpHistory.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSource;
    private ComboBox cmbSource;
    private Label lblTarget;
    private ComboBox cmbTarget;
    private Label lblSourceText;
    private TextBox txtSource;
    private Label lblCharCount;
    private Button btnTranslate;
    private Button btnClear;
    private Label lblResultText;
    private TextBox txtResult;
    private Label lblStatus;
    private Button btnSwap;
    private GroupBox grpHistory;
    private ListView lvHistory;
    private ColumnHeader colTime;
    private ColumnHeader colLanguages;
    private ColumnHeader colText;
    private ColumnHeader colTranslation;
    private Button btnSaveHistory;
    private Button btnSpeak;
}
