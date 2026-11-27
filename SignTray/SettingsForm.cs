namespace SignTray;

public partial class SettingsForm : Form
{
    private readonly AppSettings _settings;

    public SettingsForm(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        txtFolderPath.Text = settings.SignaturesFolderPath;
        chkAutoStart.Checked = settings.AutoStart;
        ThemeColors.SetDarkTitleBar(this);
    }

    private void BtnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog();
        if (Directory.Exists(txtFolderPath.Text))
            dialog.SelectedPath = txtFolderPath.Text;

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            txtFolderPath.Text = dialog.SelectedPath;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var path = txtFolderPath.Text.Trim();

        if (string.IsNullOrEmpty(path))
        {
            MessageBox.Show("Укажите путь к папке с подписями.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!Directory.Exists(path))
        {
            var result = MessageBox.Show(
                "Указанная папка не существует. Создать её?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Directory.CreateDirectory(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось создать папку: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                return;
            }
        }

        _settings.SignaturesFolderPath = path;
        _settings.AutoStart = chkAutoStart.Checked;
        DialogResult = DialogResult.OK;
    }
}