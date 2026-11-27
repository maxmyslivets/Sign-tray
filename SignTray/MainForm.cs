using System.Runtime.InteropServices;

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
            var bytes = File.ReadAllBytes(signature.FilePath);

            // Detect file type by magic bytes, NOT by extension.
            // Many files named .jpg are actually PNG with transparency.
            var fileIsPng = bytes.Length > 8 &&
                bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
                bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A;

            if (fileIsPng)
            {
                // PNG (even if named .jpg): copy raw PNG bytes + DIB with alpha.
                // Stream must NOT be disposed — clipboard takes ownership.
                var pngStream = new MemoryStream(bytes);
                try
                {
                    var dataObject = new DataObject();

                    // 1) Raw PNG format — perfect alpha
                    dataObject.SetData("PNG", pngStream);

                    // 2) DIB with alpha for Office
                    using var img = new Bitmap(Image.FromStream(new MemoryStream(bytes)));
                    var dibStream = ConvertBitmapToDibWithAlpha(img);
                    dataObject.SetData("DeviceIndependentBitmap", dibStream);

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
                // True JPEG (no alpha channel possible): standard SetImage.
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

    /// <summary>
    /// Converts a Bitmap to a DeviceIndependentBitmap (DIB) byte stream
    /// that preserves the alpha channel in clipboard transfers.
    /// </summary>
    private static MemoryStream ConvertBitmapToDibWithAlpha(Bitmap bitmap)
    {
        int width = bitmap.Width;
        int height = bitmap.Height;

        // DIB is stored bottom-up, each row padded to 4 bytes
        int stride = (width * 32 + 31) / 8;

        // BITMAPINFOHEADER (40 bytes) + pixel data
        int headerSize = 40;
        int imageSize = stride * height;
        int totalSize = headerSize + imageSize;

        var ms = new MemoryStream(totalSize);
        var bw = new BinaryWriter(ms);

        // BITMAPINFOHEADER
        bw.Write(headerSize);                  // biSize
        bw.Write(width);                       // biWidth
        bw.Write(height);                      // biHeight (positive = bottom-up)
        bw.Write((short)1);                    // biPlanes
        bw.Write((short)32);                   // biBitCount
        bw.Write(0);                           // biCompression (BI_RGB)
        bw.Write(imageSize);                   // biSizeImage
        bw.Write(0);                           // biXPelsPerMeter
        bw.Write(0);                           // biYPelsPerMeter
        bw.Write(0);                           // biClrUsed
        bw.Write(0);                           // biClrImportant

        // Pixel data: BGRA, bottom-up rows
        var rect = new Rectangle(0, 0, width, height);
        var bmpData = bitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadOnly,
            System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        try
        {
            int rowSize = Math.Abs(bmpData.Stride);
            byte[] row = new byte[rowSize];
            IntPtr ptr = bmpData.Scan0;

            // Write rows from bottom to top (DIB is bottom-up)
            for (int y = height - 1; y >= 0; y--)
            {
                Marshal.Copy(IntPtr.Add(ptr, y * bmpData.Stride), row, 0, rowSize);
                bw.Write(row, 0, rowSize);
            }
        }
        finally
        {
            bitmap.UnlockBits(bmpData);
        }
        bw.Flush();
        ms.Position = 0;

        return ms;
    }
}
