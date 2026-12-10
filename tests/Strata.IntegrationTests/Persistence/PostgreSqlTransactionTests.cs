using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace Strata.IntegrationTests.Persistence;

public sealed class PostgreSqlTransactionTests
{
    [Fact]
    public async Task RollbackDiscardsAnUncommittedWriteInPostgreSql18()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));
        var cancellationToken = timeout.Token;
        await using var database = new PostgreSqlBuilder("postgres:18.7").Build();
        await database.StartAsync(cancellationToken);

        var options = new DbContextOptionsBuilder().UseNpgsql(database.GetConnectionString()).Options;
        await using var context = new DbContext(options);
        await context.Database.OpenConnectionAsync(cancellationToken);

        var version = await context.Database
            .SqlQueryRaw<int>("SELECT current_setting('server_version_num')::integer AS \"Value\"")
            .SingleAsync(cancellationToken);
        Assert.InRange(version, 180000, 189999);

        await context.Database.ExecuteSqlRawAsync("CREATE TEMP TABLE transaction_probe (value integer NOT NULL)", cancellationToken);
        await using (var transaction = await context.Database.BeginTransactionAsync(cancellationToken))
        {
            await context.Database.ExecuteSqlRawAsync("INSERT INTO transaction_probe VALUES (42)", cancellationToken);
            var value = await context.Database
                .SqlQueryRaw<int>("SELECT value AS \"Value\" FROM transaction_probe")
                .SingleAsync(cancellationToken);
            Assert.Equal(42, value);

            await transaction.RollbackAsync(cancellationToken);
        }

        var count = await context.Database
            .SqlQueryRaw<int>("SELECT count(*)::integer AS \"Value\" FROM transaction_probe")
            .SingleAsync(cancellationToken);
        Assert.Equal(0, count);
    }
}
