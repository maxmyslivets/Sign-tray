namespace SignTray;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private NotifyIcon trayIcon;
    private ContextMenuStrip trayMenu;
    private ToolStripMenuItem settingsMenuItem;
    private ToolStripMenuItem exitMenuItem;
    private IntPtr _trayIconHandle;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        if (_trayIconHandle != IntPtr.Zero)
        {
            NativeMethods.DestroyIcon(_trayIconHandle);
            _trayIconHandle = IntPtr.Zero;
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // --- Dark context menu ---
        trayMenu = new ContextMenuStrip(components);
        trayMenu.BackColor = ThemeColors.Surface;
        trayMenu.ForeColor = ThemeColors.TextPrimary;
        trayMenu.ShowImageMargin = false;

        settingsMenuItem = new ToolStripMenuItem("Настройки")
        {
            BackColor = ThemeColors.Surface,
            ForeColor = ThemeColors.TextPrimary
        };
        exitMenuItem = new ToolStripMenuItem("Выход")
        {
            BackColor = ThemeColors.Surface,
            ForeColor = ThemeColors.TextPrimary
        };

        settingsMenuItem.MouseEnter += (_, _) => settingsMenuItem.BackColor = ThemeColors.SurfaceHover;
        settingsMenuItem.MouseLeave += (_, _) => settingsMenuItem.BackColor = ThemeColors.Surface;
        exitMenuItem.MouseEnter += (_, _) => exitMenuItem.BackColor = ThemeColors.SurfaceHover;
        exitMenuItem.MouseLeave += (_, _) => exitMenuItem.BackColor = ThemeColors.Surface;

        trayMenu.Items.Add(settingsMenuItem);
        trayMenu.Items.Add(new ToolStripSeparator());
        trayMenu.Items.Add(exitMenuItem);

        settingsMenuItem.Click += SettingsMenuItem_Click;
        exitMenuItem.Click += ExitMenuItem_Click;

        // --- Tray icon (white "Sg" on dark blue square, visible on any background) ---
        var iconBitmap = new System.Drawing.Bitmap(16, 16);
        using (var g = System.Drawing.Graphics.FromImage(iconBitmap))
        {
            g.Clear(ThemeColors.TrayIconBg);
            using var font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            using var brush = new SolidBrush(Color.White);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.DrawString("Sg", font, brush, 0, 0);
        }
        _trayIconHandle = iconBitmap.GetHicon();
        var icon = System.Drawing.Icon.FromHandle(_trayIconHandle);

        trayIcon = new NotifyIcon(components)
        {
            Icon = icon,
            Text = "Sign Tray",
            ContextMenuStrip = trayMenu,
            Visible = true
        };

        trayIcon.Click += TrayIcon_Click;

        // Main form is hidden by default
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
        Load += MainForm_Load;
    }
}

internal static class NativeMethods
{
    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    public static extern bool DestroyIcon(IntPtr hIcon);
}