namespace SignTray;

partial class SignPopupForm
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel flowPanel;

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
        components = new System.ComponentModel.Container();

        flowPanel = new FlowLayoutPanel
        {
            AutoScroll = true,
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            BackColor = ThemeColors.Background
        };

        Controls.Add(flowPanel);
    }
}