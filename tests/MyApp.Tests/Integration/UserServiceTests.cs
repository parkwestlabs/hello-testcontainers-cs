using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Data;
using MyApp.Services;

namespace MyApp.Tests.Integration;

[TestClass]
public class UserServiceTests
{
    private IDbContextFactory<MyDbContext> _contextFactory = null!;
    private ServiceProvider _serviceProvider = null!;

    [TestInitialize]
    public async Task TestInitializeAsync()
    {
        // テストごとに専用のデータベースを作成して、他のテストと分離する
        var connectionString = await TestSetup.CreateDatabaseAsync(TestContext.CancellationToken);

        var services = new ServiceCollection();
        _ = services.AddDbContextFactory<MyDbContext>(options =>
            options.UseNpgsql(connectionString));

        _serviceProvider = services.BuildServiceProvider();
        _contextFactory = _serviceProvider.GetRequiredService<IDbContextFactory<MyDbContext>>();

        // Migrations/ のマイグレーションを適用する（モデルから直接作ると、マイグレーションの不備を検出できないため）
        using var context = await _contextFactory.CreateDbContextAsync(TestContext.CancellationToken);
        await context.Database.MigrateAsync(TestContext.CancellationToken);
    }

    [TestCleanup]
    public async Task TestCleanupAsync()
    {
        if (_serviceProvider is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }

    [TestMethod]
    public async Task AddUserAsync_ShouldSaveUserToDatabase()
    {
        // Arrange (準備)
        var userService = new UserService(_contextFactory);
        var testName = "Alice";

        // Act (実行)
        await userService.AddUserAsync(testName);

        // Assert (検証)
        using var context = await _contextFactory.CreateDbContextAsync(TestContext.CancellationToken);
        var user = await context.Users.FirstOrDefaultAsync(u => u.Name == testName, TestContext.CancellationToken);

        Assert.IsNotNull(user);
        Assert.AreEqual(testName, user.Name);
        Assert.IsGreaterThan(0, user.Id); // 自動採番されているか
    }

    [TestMethod]
    public async Task AddUserAsync_ShouldOnlyContainUsersAddedInThisTest()
    {
        // Arrange (準備)
        var userService = new UserService(_contextFactory);

        // Act (実行)
        for (var i = 0; i < 20; i++)
        {
            await userService.AddUserAsync($"User{i}");
        }

        // Assert (検証)：他のテストが追加したユーザーが混ざっていないこと（DBが分離されていること）
        using var context = await _contextFactory.CreateDbContextAsync(TestContext.CancellationToken);
        var count = await context.Users.CountAsync(TestContext.CancellationToken);

        Assert.AreEqual(20, count);
    }

    [TestMethod]
    public async Task GetUsersAsync_ShouldReturnUsersInIdOrder()
    {
        // Arrange (準備)
        var userService = new UserService(_contextFactory);
        await userService.AddUserAsync("Bob");
        await userService.AddUserAsync("Carol");

        // Act (実行)
        var users = await userService.GetUsersAsync();

        // Assert (検証)
        var expectedNames = new[] { "Bob", "Carol" };
        Assert.AreSequenceEqual(expectedNames, users.Select(u => u.Name).ToList());
        Assert.IsLessThan(users[1].Id, users[0].Id);
    }

    public TestContext TestContext { get; set; } = null!; // suppress CS8618 for dotnet format
}
