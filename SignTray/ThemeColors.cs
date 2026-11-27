using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SignTray;

public static class ThemeColors
{
    public static readonly Color Background = Color.FromArgb(0x15, 0x1A, 0x28);
    public static readonly Color Surface = Color.FromArgb(0x2D, 0x2D, 0x2D);
    public static readonly Color SurfaceHover = Color.FromArgb(0x3E, 0x3E, 0x3E);
    public static readonly Color Border = Color.FromArgb(0x4A, 0x4A, 0x4A);
    public static readonly Color TextPrimary = Color.FromArgb(0xE0, 0xE0, 0xE0);
    public static readonly Color TextSecondary = Color.FromArgb(0xA0, 0xA0, 0xA0);
    public static readonly Color Accent = Color.FromArgb(0x00, 0x78, 0xD4);
    public static readonly Color AccentLight = Color.FromArgb(0x1A, 0x8C, 0xE8);
    public static readonly Color ButtonBg = Color.FromArgb(0x3E, 0x3E, 0x3E);
    public static readonly Color ButtonHover = Color.FromArgb(0x50, 0x50, 0x50);
    public static readonly Color CardBg = Color.FromArgb(0xE7, 0xF1, 0xF9);
    public static readonly Color CardBorder = Color.FromArgb(0xC0, 0xD0, 0xE0);
    public static readonly Color CardText = Color.FromArgb(0x1A, 0x1A, 0x2E);
    public static readonly Color TrayIconBg = Color.FromArgb(0x00, 0x5A, 0x9E);

    public static void ApplyToForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
    }

    public static void ApplyToButton(Button btn)
    {
        btn.BackColor = ButtonBg;
        btn.ForeColor = TextPrimary;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Border;
        btn.FlatAppearance.MouseOverBackColor = ButtonHover;
        btn.FlatAppearance.MouseDownBackColor = SurfaceHover;
    }

    public static void ApplyToTextBox(TextBox tb)
    {
        tb.BackColor = Surface;
        tb.ForeColor = TextPrimary;
        tb.BorderStyle = BorderStyle.FixedSingle;
    }

    public static void ApplyToLabel(Label lbl)
    {
        lbl.ForeColor = TextPrimary;
    }

    /// <summary>
    /// Enables dark title bar via DWM. Works on Windows 10 20H1+ and Windows 11.
    /// </summary>
    public static void SetDarkTitleBar(Form form)
    {
        if (Environment.OSVersion.Version.Major < 10) return;

        try
        {
            var useDarkMode = 1;
            DwmSetWindowAttribute(
                form.Handle,
                DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref useDarkMode,
                sizeof(int));
        }
        catch
        {
            // ignore if DWM API is unavailable
        }
    }

    /// <summary>
    /// Forces dark scrollbars on a control via SetWindowTheme.
    /// Call after the control's handle is created.
    /// </summary>
    public static void SetDarkScrollBar(Control control)
    {
        try
        {
            SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        }
        catch
        {
            // ignore if API is unavailable
        }
    }

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    [DllImport("dwmapi.dll", PreserveSig = false)]
    private static extern void DwmSetWindowAttribute(
        IntPtr hwnd,
        int attr,
        ref int attrValue,
        int attrSize);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string? pszSubIdList);

    /// <summary>
    /// Creates a rounded rectangle GraphicsPath for use with Region or drawing.
    /// </summary>
    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var r = radius;

        if (r <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        // Ensure radius doesn't exceed half the smaller dimension
        r = Math.Min(r, Math.Min(bounds.Width, bounds.Height) / 2);

        path.AddArc(bounds.X, bounds.Y, r * 2, r * 2, 180, 90);
        path.AddArc(bounds.Right - r * 2, bounds.Y, r * 2, r * 2, 270, 90);
        path.AddArc(bounds.Right - r * 2, bounds.Bottom - r * 2, r * 2, r * 2, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - r * 2, r * 2, r * 2, 90, 90);
        path.CloseFigure();

        return path;
    }

    /// <summary>
    /// Applies a rounded rectangle region to a control.
    /// </summary>
    public static void ApplyRoundedRegion(Control control, int radius)
    {
        using var path = RoundedRect(new Rectangle(0, 0, control.Width, control.Height), radius);
        control.Region = new Region(path);
    }
}