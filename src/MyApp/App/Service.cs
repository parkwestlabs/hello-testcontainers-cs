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
}
