using Dealora.Api.Data;
using Dealora.Api.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dealora.Api.Tests;

public sealed class MarketplaceDataTests
{
    private static async Task<(SqliteConnection Connection, DealoraDbContext Db)> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<DealoraDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new DealoraDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return (connection, db);
    }

    [Fact]
    public async Task CategorySlugMustBeUnique()
    {
        var (connection, db) = await CreateDatabaseAsync();
        await using (connection)
        await using (db)
        {
            db.Categories.Add(new Category { Name = "Food", Slug = "food" });
            await db.SaveChangesAsync();

            db.Categories.Add(new Category { Name = "Food again", Slug = "food" });

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        }
    }

    [Fact]
    public async Task MarketplaceSeedCanBeRunMoreThanOnceWithoutDuplicatingBaseCatalog()
    {
        var (connection, db) = await CreateDatabaseAsync();
        await using (connection)
        await using (db)
        {
            await DealoraSeed.InitializeAsync(db);
            var categoryCount = await db.Categories.CountAsync();
            var offerCount = await db.Offers.CountAsync();

            await DealoraSeed.InitializeAsync(db);

            Assert.Equal(categoryCount, await db.Categories.CountAsync());
            Assert.Equal(offerCount, await db.Offers.CountAsync());
        }
    }

    [Fact]
    public void NewVendorApplicationsStartInPendingValidationState()
    {
        var application = new VendorApplication
        {
            BusinessName = "Test business",
            ContactName = "Test contact",
            Email = "test@example.com",
            Phone = "+910000000000",
            City = "Patna",
            PasswordHash = "test-hash"
        };

        Assert.Equal("PendingValidation", application.Status);
        Assert.Null(application.ValidatedAt);
        Assert.Null(application.ReviewedAt);
    }
}
