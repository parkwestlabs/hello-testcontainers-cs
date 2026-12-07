using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;

namespace MyApp.Services;

public class UserService(IDbContextFactory<MyDbContext> contextFactory)
{
    public async Task AddUserAsync(string name)
    {
        using var context = await contextFactory.CreateDbContextAsync();

        _ = context.Users.Add(new User { Name = name });
        _ = await context.SaveChangesAsync();
    }

    public async Task<List<User>> GetUsersAsync()
    {
        using var context = await contextFactory.CreateDbContextAsync();

        // 変更しないので追跡しない
        return await context.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
    }
}
