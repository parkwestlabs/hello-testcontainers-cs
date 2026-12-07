using Bunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Components.Pages;
using MyApp.Data;
using MyApp.Services;

namespace MyApp.Tests.Components;

[TestClass]
public class UsersPageTests : BunitContext
{
    [TestMethod]
    public async Task Page_ShowsEmptyMessage_WhenNoUsersExist()
    {
        var cut = await RenderUsersPageAsync();

        Assert.Contains("ユーザーはまだいません", cut.Markup);
    }

    [TestMethod]
    public async Task AddUser_ShowsValidationError_WhenNameIsEmpty()
    {
        var cut = await RenderUsersPageAsync();

        await cut.Find("form").SubmitAsync();

        await cut.WaitForAssertionAsync(() => Assert.Contains("名前は必須項目です。", cut.Markup));
    }

    [TestMethod]
    public async Task AddUser_ShowsNewUserInList_WhenNameIsValid()
    {
        var cut = await RenderUsersPageAsync();

        await cut.Find("input#user-name").ChangeAsync("Alice");
        await cut.Find("form").SubmitAsync();

        await cut.WaitForAssertionAsync(() => Assert.Contains("Alice", cut.Markup));
    }

    // テストごとに専用の DB を作り、マイグレーションを適用してから Users ページを描画する
    // 一覧の読み込みが終わるまで待つ（「Loading...」のままで操作しないため）
    private async Task<IRenderedComponent<Users>> RenderUsersPageAsync()
    {
        await RegisterServicesAsync();

        var cut = Render<Users>();
        await cut.WaitForAssertionAsync(() => Assert.Contains("ユーザーはまだいません", cut.Markup));

        return cut;
    }

    private async Task RegisterServicesAsync()
    {
        var connectionString = await TestSetup.CreateDatabaseAsync(TestContext.CancellationToken);

        var dbOptions = new DbContextOptionsBuilder<MyDbContext>().UseNpgsql(connectionString).Options;
        await using (var context = new MyDbContext(dbOptions))
        {
            await context.Database.MigrateAsync(TestContext.CancellationToken);
        }

        _ = Services.AddDbContextFactory<MyDbContext>(options => options.UseNpgsql(connectionString));
        _ = Services.AddScoped<UserService>();
    }

    // bUnit の TestContext と名前が衝突するため、MSTest 側の型を完全修飾名で指定する
    public Microsoft.VisualStudio.TestTools.UnitTesting.TestContext TestContext { get; set; } = null!; // suppress CS8618 for dotnet format
}
