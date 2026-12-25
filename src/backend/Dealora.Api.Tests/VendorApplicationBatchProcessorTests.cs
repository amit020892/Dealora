using Dealora.Api.Data;
using Dealora.Api.Models;
using Dealora.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Dealora.Api.Tests;

public sealed class VendorApplicationBatchProcessorTests
{
    [Fact]
    public async Task ValidApplicationIsValidatedAndAdminReceivesOneTimeReviewLink()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var email = new RecordingEmailSender();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<DealoraDbContext>(options => options.UseSqlite(connection));
        services.AddScoped<IDealoraEmailSender>(_ => email);
        await using var provider = services.BuildServiceProvider();

        await using (var scope = provider.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.VendorApplications.Add(new VendorApplication
            {
                BusinessName = "Patna Test Cafe",
                ContactName = "Test Owner",
                Email = "owner@example.test",
                Phone = "+91 9876543210",
                City = "Patna",
                PasswordHash = "test-password-hash"
            });
            await db.SaveChangesAsync();
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["PortalUrls:Admin"] = "https://admin.example.test",
            ["Email:AdminReviewTo"] = "admin@example.test"
        }).Build();

        var processor = new VendorApplicationBatchProcessor(
            provider.GetRequiredService<IServiceScopeFactory>(),
            configuration,
            provider.GetRequiredService<ILogger<VendorApplicationBatchProcessor>>());

        await processor.ProcessBatchAsync(CancellationToken.None);

        await using (var scope = provider.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
            var application = await db.VendorApplications.SingleAsync();
            Assert.Equal("AwaitingAdminApproval", application.Status);
            Assert.NotNull(application.ValidatedAt);
            Assert.NotNull(application.ApprovalTokenExpiresAt);
            Assert.Equal(64, application.ApprovalTokenHash.Length);
            Assert.Single(email.Messages);
            Assert.Equal("admin@example.test", email.Messages[0].To);
            Assert.Contains("approvalToken=", email.Messages[0].Body);
            Assert.Contains("Approval still requires an authenticated administrator.", email.Messages[0].Body);
        }
    }

    [Fact]
    public async Task InvalidApplicationIsMarkedAsValidationFailedWithoutEmail()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var email = new RecordingEmailSender();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<DealoraDbContext>(options => options.UseSqlite(connection));
        services.AddScoped<IDealoraEmailSender>(_ => email);
        await using var provider = services.BuildServiceProvider();

        await using (var scope = provider.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.VendorApplications.Add(new VendorApplication
            {
                BusinessName = "X",
                ContactName = "A",
                Email = "not-an-email",
                Phone = "123",
                City = "",
                PasswordHash = "test-password-hash"
            });
            await db.SaveChangesAsync();
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var processor = new VendorApplicationBatchProcessor(
            provider.GetRequiredService<IServiceScopeFactory>(),
            configuration,
            provider.GetRequiredService<ILogger<VendorApplicationBatchProcessor>>());

        await processor.ProcessBatchAsync(CancellationToken.None);

        await using var verifyScope = provider.CreateAsyncScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<DealoraDbContext>();
        var application = await verifyDb.VendorApplications.SingleAsync();
        Assert.Equal("ValidationFailed", application.Status);
        Assert.NotNull(application.ValidatedAt);
        Assert.Empty(email.Messages);
    }

    private sealed class RecordingEmailSender : IDealoraEmailSender
    {
        public List<EmailMessage> Messages { get; } = [];

        public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
        {
            Messages.Add(new EmailMessage(to, subject, htmlBody));
            return Task.CompletedTask;
        }
    }

    private sealed record EmailMessage(string To, string Subject, string Body);
}
