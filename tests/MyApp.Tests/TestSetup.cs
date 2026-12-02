using Npgsql;
using Testcontainers.PostgreSql;

namespace MyApp.Tests;

[TestClass]
public static class TestSetup
{
    // 全テストで共有するコンテナインスタンス
    private static PostgreSqlContainer PostgresContainer { get; set; } = null!;

    // テストごとに専用のデータベースを作成し、接続文字列を返す
    // 並列実行されるテスト同士がデータを削除・再作成して干渉しないようにするため
    public static async Task<string> CreateDatabaseAsync(CancellationToken cancellationToken)
    {
        // 接続先は既定の "test_db"（AssemblyInitializeAsync で作成）。CREATE DATABASE の実行にだけ使う
        var builder = new NpgsqlConnectionStringBuilder(PostgresContainer.GetConnectionString());
        var databaseName = $"test_{Guid.NewGuid():N}";

        await using (var connection = new NpgsqlConnection(builder.ConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new NpgsqlCommand($"CREATE DATABASE \"{databaseName}\"", connection);
            _ = await command.ExecuteNonQueryAsync(cancellationToken);
        }

        builder.Database = databaseName;
        return builder.ConnectionString;
    }

    [AssemblyInitialize]
    public static async Task AssemblyInitializeAsync(TestContext context)
    {
        // 1回だけコンテナを起動
        // WithDatabase("test_db") は既定の接続先を作る。テストデータは入れず、
        // CreateDatabaseAsync が CREATE DATABASE を実行するための接続先としてだけ使う
        PostgresContainer = new PostgreSqlBuilder(image: "postgres:18-alpine")
            .WithDatabase("test_db")
            .Build();

        await PostgresContainer.StartAsync(context.CancellationToken);
    }

    [AssemblyCleanup]
    public static async Task AssemblyCleanupAsync(TestContext testContext)
    {
        // 全テスト終了後にコンテナを停止・削除
        if (PostgresContainer != null)
        {
            await PostgresContainer.StopAsync(testContext.CancellationToken);
            await PostgresContainer.DisposeAsync();
        }
    }
}
