using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MyApp.Tests.Integration;

// アプリ全体を Program.cs から環境ごとに起動し、DI、主要ページの応答を確認する（起動時のマイグレーションは Development のみ）
[TestClass]
public class AppStartupTests
{
    [TestMethod]
    public async Task App_StartsWithMigratedDatabase_AndServesPages()
    {
        // テストごとに専用の DB を用意する。マイグレーションはアプリの起動時に適用される（Development）
        var connectionString = await TestSetup.CreateDatabaseAsync(TestContext.CancellationToken);

        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            _ = builder.UseEnvironment("Development");
            _ = builder.UseSetting("ConnectionStrings:Default", connectionString);
        });
        using var client = factory.CreateClient();

        using var home = await client.GetAsync("/", TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.OK, home.StatusCode);

        // マイグレーション済みの空の DB なので、空のメッセージが表示される
        using var users = await client.GetAsync("/users", TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.OK, users.StatusCode);
        var html = await users.Content.ReadAsStringAsync(TestContext.CancellationToken);
        Assert.Contains("ユーザーはまだいません", html);
    }

    [TestMethod]
    public async Task App_StartsInProduction_AndServesHomePage()
    {
        // Production では例外ハンドラや HSTS の設定が入る（Development では動かない部分）
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            _ = builder.UseEnvironment("Production");
        });
        using var client = factory.CreateClient();

        using var home = await client.GetAsync("/", TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.OK, home.StatusCode);
    }

    // suppress CS8618 for dotnet format
    public TestContext TestContext { get; set; } = null!;
}
