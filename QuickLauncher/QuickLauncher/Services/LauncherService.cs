using System.Diagnostics;

namespace QuickLauncher.Services;

public class LauncherService
{
    public void Launch(string target)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = target,
            UseShellExecute = true
        });
    }
}