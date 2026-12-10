using Microsoft.EntityFrameworkCore;
using QuickLauncher.Data;
using QuickLauncher.Models;

namespace QuickLauncher.Services;

public class LauncherDataService
{
    public async Task<LauncherItem> AddAsync(string name, string target, LauncherType type)
    {
        using var db = new LauncherDbContext();

        var item = new LauncherItem
        {
            Name = name,
            Target = target,
            Type = type
        };

        db.LauncherItems.Add(item);
        await db.SaveChangesAsync();

        return item;
    }

    public async Task<List<LauncherItem>> GetAllAsync()
    {
        using var db = new LauncherDbContext();

        return await db.LauncherItems
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .ToListAsync();
    }

    public async Task<LauncherItem?> GetByIdAsync(int id)
    {
        using var db = new LauncherDbContext();

        return await db.LauncherItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);
    }

    public async Task<bool> UpdateAsync(
    int id,
    string name,
    string target,
    LauncherType type)
    {
        using var db = new LauncherDbContext();

        var item = await db.LauncherItems.FindAsync(id);

        if (item is null)
            return false;

        item.Name = name;
        item.Target = target;
        item.Type = type;

        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = new LauncherDbContext();

        var item = await db.LauncherItems.FindAsync(id);

        if (item is null)
            return false;
        db.LauncherItems.Remove(item);

        await db.SaveChangesAsync();

        return true;
    }
}