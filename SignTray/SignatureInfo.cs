namespace SignTray;

public class SignatureInfo
{
    public string FilePath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public Image? Thumbnail { get; set; }
}