using Microsoft.EntityFrameworkCore;

namespace MyApp.App;

public class UserService(IDbContextFactory<MyDbContext> contextFactory)
{
    // テスト対象：ユーザーを保存する
    public async Task AddUserAsync(string name)
    {
        using var context = await contextFactory.CreateDbContextAsync();

        _ = context.Users.Add(new User { Name = name });
        _ = await context.SaveChangesAsync();
    }

    // テスト対象：ユーザー一覧を ID 順に返す（変更しないので追跡しない）
    public async Task<List<User>> GetUsersAsync()
    {
        using var context = await contextFactory.CreateDbContextAsync();

        return await context.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
    }
}
