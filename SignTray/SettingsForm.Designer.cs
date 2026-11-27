namespace SignTray;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtFolderPath;
    private Button btnBrowse;
    private Button btnSave;
    private Button btnCancel;
    private Label lblFolderPath;
    private CheckBox chkAutoStart;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblFolderPath = new Label();
        txtFolderPath = new TextBox();
        btnBrowse = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        chkAutoStart = new CheckBox();
        SuspendLayout();

        // lblFolderPath
        lblFolderPath.Text = "Путь к папке с подписями:";
        lblFolderPath.Location = new Point(12, 15);
        lblFolderPath.Size = new Size(460, 20);
        lblFolderPath.ForeColor = ThemeColors.TextPrimary;

        // txtFolderPath
        txtFolderPath.Location = new Point(12, 38);
        txtFolderPath.Size = new Size(380, 27);
        txtFolderPath.TabIndex = 0;
        ThemeColors.ApplyToTextBox(txtFolderPath);

        // btnBrowse
        btnBrowse.Text = "Обзор...";
        btnBrowse.Location = new Point(398, 36);
        btnBrowse.Size = new Size(80, 30);
        btnBrowse.TabIndex = 1;
        ThemeColors.ApplyToButton(btnBrowse);
        btnBrowse.Click += BtnBrowse_Click;

        // btnSave
        btnSave.Text = "Сохранить";
        btnSave.Location = new Point(310, 80);
        btnSave.Size = new Size(80, 30);
        btnSave.TabIndex = 2;
        ThemeColors.ApplyToButton(btnSave);
        btnSave.Click += BtnSave_Click;

        // chkAutoStart
        chkAutoStart.Text = "Автозапуск при входе в Windows";
        chkAutoStart.Location = new Point(12, 72);
        chkAutoStart.Size = new Size(280, 24);
        chkAutoStart.TabIndex = 4;
        chkAutoStart.ForeColor = ThemeColors.TextPrimary;
        chkAutoStart.BackColor = ThemeColors.Background;
        chkAutoStart.FlatStyle = FlatStyle.Flat;
        chkAutoStart.Checked = true;

        // btnCancel
        btnCancel.Text = "Отмена";
        btnCancel.Location = new Point(396, 110);
        btnCancel.Size = new Size(80, 30);
        btnCancel.TabIndex = 3;
        ThemeColors.ApplyToButton(btnCancel);
        btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

        // btnSave
        btnSave.Text = "Сохранить";
        btnSave.Location = new Point(310, 110);
        btnSave.Size = new Size(80, 30);
        btnSave.TabIndex = 2;
        ThemeColors.ApplyToButton(btnSave);
        btnSave.Click += BtnSave_Click;

        // SettingsForm
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ClientSize = new Size(490, 155);
        Controls.Add(lblFolderPath);
        Controls.Add(txtFolderPath);
        Controls.Add(btnBrowse);
        Controls.Add(chkAutoStart);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Настройки Sign Tray";
        BackColor = ThemeColors.Background;
        ForeColor = ThemeColors.TextPrimary;
        Opacity = 0.97;
        ResumeLayout(false);
        PerformLayout();
    }
}