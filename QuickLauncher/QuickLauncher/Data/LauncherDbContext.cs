using Microsoft.EntityFrameworkCore;
using QuickLauncher.Models;
using System.IO;

namespace QuickLauncher.Data;

public class LauncherDbContext : DbContext
{
    public DbSet<LauncherItem> LauncherItems { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "QuickLauncher");

        Directory.CreateDirectory(folder);

        string dbPath = Path.Combine(folder, "launcher.db");

        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}