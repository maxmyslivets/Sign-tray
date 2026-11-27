using System.Drawing.Drawing2D;

namespace SignTray;

public partial class SignPopupForm : Form
{
    private const int CardsPerRow = 2;
    private const int CardWidth = 140;
    private const int CardHeight = 110;

    public event Action<SignatureInfo>? SignatureClicked;

    public SignPopupForm(List<SignatureInfo> signatures)
    {
        InitializeComponent();

        var rows = (int)Math.Ceiling((double)signatures.Count / CardsPerRow);
        var cols = Math.Min(signatures.Count, CardsPerRow);

        Width = cols * (CardWidth + 10) + 38;
        Height = Math.Min(rows * (CardHeight + 10) + 38, 600);

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = ThemeColors.Background;
        ForeColor = ThemeColors.TextPrimary;
        Opacity = 0.97;

        // Force handle creation to apply dark scrollbar theme and rounded corners
        _ = flowPanel.Handle;
        ThemeColors.SetDarkScrollBar(flowPanel);
        ThemeColors.ApplyRoundedRegion(this, 12);
        Resize += (_, _) => ThemeColors.ApplyRoundedRegion(this, 12);

        foreach (var sig in signatures)
        {
            var card = CreateCard(sig);
            flowPanel.Controls.Add(card);
        }
    }

    private Panel CreateCard(SignatureInfo sig)
    {
        var panel = new Panel
        {
            Width = CardWidth,
            Height = CardHeight,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = ThemeColors.CardBg,
            Cursor = Cursors.Hand,
            Tag = sig
        };

        // Rounded corners
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var path = ThemeColors.RoundedRect(r, 8);
            using var pen = new Pen(ThemeColors.CardBorder);
            e.Graphics.DrawPath(pen, path);
        };
        ThemeColors.ApplyRoundedRegion(panel, 8);

        var pictureBox = new PictureBox
        {
            Image = sig.Thumbnail,
            SizeMode = PictureBoxSizeMode.Zoom,
            Location = new Point(5, 5),
            Width = CardWidth - 12,
            Height = 68,
            BackColor = ThemeColors.CardBg
        };

        var label = new Label
        {
            Text = sig.DisplayName,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(2, 76),
            Width = CardWidth - 6,
            Height = 35,
            Font = new Font("Segoe UI", 8F, FontStyle.Regular),
            ForeColor = ThemeColors.CardText,
            AutoEllipsis = true
        };

        panel.Controls.Add(pictureBox);
        panel.Controls.Add(label);

        panel.Click += (_, _) => SignatureClicked?.Invoke(sig);
        pictureBox.Click += (_, _) => SignatureClicked?.Invoke(sig);
        label.Click += (_, _) => SignatureClicked?.Invoke(sig);

        return panel;
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_ACTIVATE = 0x0006;
        const int WM_ACTIVATEAPP = 0x001C;
        const int WA_INACTIVE = 0;

        if ((m.Msg == WM_ACTIVATE && (int)m.WParam == WA_INACTIVE) ||
            (m.Msg == WM_ACTIVATEAPP && (int)m.WParam == 0))
        {
            BeginInvoke(Close);
            return;
        }

        base.WndProc(ref m);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // Force activation so WM_ACTIVATE works from the start
        Activate();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        // Dispose all thumbnail images
        foreach (Control ctrl in flowPanel.Controls)
        {
            if (ctrl is Panel panel)
            {
                foreach (Control subCtrl in panel.Controls)
                {
                    if (subCtrl is PictureBox pb && pb.Image != null)
                    {
                        pb.Image.Dispose();
                    }
                }
            }
        }
    }
}