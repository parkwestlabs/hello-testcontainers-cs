using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Components.Layout;
using MyApp.Components.Pages;
using MyApp.Data;
using MyApp.Services;

namespace MyApp.Tests.Components;

[TestClass]
public class AppErrorBoundaryTests : BunitContext
{
    [TestMethod]
    public async Task ShowsErrorMessage_WhenDatabaseIsUnavailable()
    {
        // 接続できない DB を指定して、ページの読み込みで例外を発生させる
        _ = Services.AddDbContextFactory<MyDbContext>(options =>
            options.UseNpgsql("Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none"));
        _ = Services.AddScoped<UserService>();

        var cut = Render<AppErrorBoundary>(parameters => parameters.AddChildContent<Users>());

        await cut.WaitForAssertionAsync(() => Assert.Contains("データベースに接続できません", cut.Markup));
    }

    [TestMethod]
    public void ShowsGenericMessage_WhenOtherErrorOccurs()
    {
        var cut = Render<AppErrorBoundary>(parameters => parameters.Add(p => p.ChildContent, _ =>
        {
            throw new InvalidOperationException("not a database error");
        }));

        Assert.Contains("問題が発生しました", cut.Markup);
        Assert.DoesNotContain("データベースに接続できません", cut.Markup);
    }

    [TestMethod]
    public async Task ResetsErrorMessage_WhenNavigating()
    {
        var failOnce = true;
        var cut = Render<AppErrorBoundary>(parameters => parameters.Add(p => p.ChildContent, builder =>
        {
            if (failOnce)
            {
                failOnce = false;
                throw new InvalidOperationException("fails on the first render only");
            }

            builder.AddMarkupContent(0, "<p>RECOVERED</p>");
        }));
        Assert.Contains("問題が発生しました", cut.Markup);

        Services.GetRequiredService<NavigationManager>().NavigateTo("/elsewhere");

        await cut.WaitForAssertionAsync(() => Assert.Contains("RECOVERED", cut.Markup));
    }
}
