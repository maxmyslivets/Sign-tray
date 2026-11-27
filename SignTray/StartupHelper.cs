using System.Runtime.InteropServices;
using System.Text;

namespace SignTray;

public static class StartupHelper
{
    private static readonly string StartupFolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Startup),
        "SignTray.lnk");

    public static bool IsEnabled()
    {
        return File.Exists(StartupFolderPath);
    }

    public static void Enable()
    {
        if (IsEnabled()) return;

        try
        {
            var exePath = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exePath)) return;

            CreateShortcut(StartupFolderPath, exePath);
        }
        catch
        {
            // ignore
        }
    }

    public static void Disable()
    {
        try
        {
            if (File.Exists(StartupFolderPath))
                File.Delete(StartupFolderPath);
        }
        catch
        {
            // ignore
        }
    }

    private static void CreateShortcut(string shortcutPath, string targetPath)
    {
        // Create a .lnk shortcut using Shell COM object
        var shellType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellType == null) return;

        var shell = Activator.CreateInstance(shellType);
        if (shell == null) return;

        try
        {
            var shortcut = shellType.InvokeMember("CreateShortcut",
                System.Reflection.BindingFlags.InvokeMethod, null, shell,
                new object[] { shortcutPath });

            if (shortcut != null)
            {
                var shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath",
                    System.Reflection.BindingFlags.SetProperty, null, shortcut,
                    new object[] { targetPath });
                shortcutType.InvokeMember("Description",
                    System.Reflection.BindingFlags.SetProperty, null, shortcut,
                    new object[] { "Sign Tray — быстрый доступ к подписям" });
                shortcutType.InvokeMember("WindowStyle",
                    System.Reflection.BindingFlags.SetProperty, null, shortcut,
                    new object[] { 7 }); // Minimized window
                shortcutType.InvokeMember("Save",
                    System.Reflection.BindingFlags.InvokeMethod, null, shortcut, null);
            }
        }
        finally
        {
            if (shell is IDisposable disposable)
                disposable.Dispose();
        }
    }
}