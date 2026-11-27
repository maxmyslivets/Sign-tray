namespace SignTray;

public partial class MainForm : Form
{
    private AppSettings _settings;
    private SignPopupForm? _popupForm;

    public MainForm()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        ApplyAutoStart();
        Hide();
    }

    private void ApplyAutoStart()
    {
        if (_settings.AutoStart)
            StartupHelper.Enable();
        else
            StartupHelper.Disable();
    }

    private void TrayIcon_Click(object? sender, EventArgs e)
    {
        // Only react to left click
        if (e is MouseEventArgs me && me.Button != MouseButtons.Left)
            return;

        ShowPopup();
    }

    private void ShowPopup()
    {
        // Close existing popup if open
        if (_popupForm != null && !_popupForm.IsDisposed)
        {
            _popupForm.Close();
            _popupForm = null;
            return;
        }

        var signatures = LoadSignatures();
        if (signatures.Count == 0)
        {
            MessageBox.Show(
                "В указанной папке не найдено PNG/JPG изображений.\nПроверьте настройки.",
                "Sign Tray",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _popupForm = new SignPopupForm(signatures);
        _popupForm.SignatureClicked += OnSignatureClicked;
        _popupForm.FormClosed += (_, _) => _popupForm = null;

        // Position near the tray area
        var screen = Screen.FromPoint(Cursor.Position);
        var workingArea = screen.WorkingArea;
        _popupForm.StartPosition = FormStartPosition.Manual;
        _popupForm.Location = new Point(
            workingArea.Right - _popupForm.Width - 10,
            workingArea.Bottom - _popupForm.Height - 10);

        _popupForm.Show();
    }

    private List<SignatureInfo> LoadSignatures()
    {
        var result = new List<SignatureInfo>();
        var folder = _settings.SignaturesFolderPath;

        if (!Directory.Exists(folder))
            return result;

        try
        {
            var files = Directory.GetFiles(folder, "*.*")
                .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToList();

            foreach (var file in files)
            {
                try
                {
                    var img = Image.FromFile(file);
                    var thumb = new Bitmap(img, 120, 60);
                    result.Add(new SignatureInfo
                    {
                        FilePath = file,
                        DisplayName = Path.GetFileNameWithoutExtension(file),
                        Thumbnail = thumb
                    });
                    img.Dispose();
                }
                catch
                {
                    // skip corrupt images
                }
            }
        }
        catch
        {
            // ignore errors
        }

        return result;
    }

    private void OnSignatureClicked(SignatureInfo signature)
    {
        try
        {
            var isPng = signature.FilePath.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
            var bytes = File.ReadAllBytes(signature.FilePath);

            if (isPng)
            {
                // Copy raw PNG bytes to preserve transparency.
                // Stream must NOT be disposed — clipboard takes ownership.
                var pngStream = new MemoryStream(bytes);
                try
                {
                    var dataObject = new DataObject();
                    dataObject.SetData("PNG", pngStream);

                    // Also add as Bitmap for compatibility with apps that don't support PNG format
                    using var img = Image.FromStream(new MemoryStream(bytes));
                    dataObject.SetData(DataFormats.Bitmap, img);

                    Clipboard.SetDataObject(dataObject, true);
                }
                catch
                {
                    pngStream.Dispose();
                    throw;
                }
            }
            else
            {
                // JPG doesn't have transparency, SetImage is fine
                using var img = Image.FromStream(new MemoryStream(bytes));
                Clipboard.SetImage(img);
            }

            _popupForm?.Close();

            // Show brief notification
            trayIcon.ShowBalloonTip(
                2000,
                "Sign Tray",
                $"Подпись \"{signature.DisplayName}\" скопирована в буфер обмена",
                ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка копирования: {ex.Message}", "Sign Tray",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SettingsMenuItem_Click(object? sender, EventArgs e)
    {
        using var settingsForm = new SettingsForm(_settings);
        if (settingsForm.ShowDialog() == DialogResult.OK)
        {
            ApplyAutoStart();
            _settings.Save();
        }
    }

    private void ExitMenuItem_Click(object? sender, EventArgs e)
    {
        trayIcon.Visible = false;
        Application.Exit();
    }
}