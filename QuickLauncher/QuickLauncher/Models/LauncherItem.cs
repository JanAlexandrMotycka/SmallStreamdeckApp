namespace QuickLauncher.Models;

public enum LauncherType
{
    Website,
    Application
}

public class LauncherItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Target { get; set; } = "";
    public LauncherType Type { get; set; }
}