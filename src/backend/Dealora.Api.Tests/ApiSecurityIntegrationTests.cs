using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.TestHost;
using Xunit;

namespace Dealora.Api.Tests;

public sealed class ApiSecurityIntegrationTests
{
    [Fact]
    public async Task PublicMarketplaceReadEndpointsRemainAnonymous()
    {
        using var factory = new DealoraApiFactory();
        using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/health")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/categories")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/offers")).StatusCode);
    }

    [Fact]
    public async Task AdminAndVendorBusinessEndpointsRequireAccessTokens()
    {
        using var factory = new DealoraApiFactory();
        using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/v1/admin/overview")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/v1/partner/offers")).StatusCode);
    }

    [Fact]
    public async Task DevelopmentAdminTokenAuthorizesAdminEndpoint()
    {
        using var factory = new DealoraApiFactory();
        using var client = factory.CreateClient();

        var login = await client.PostAsJsonAsync("/api/v1/demo/login", new
        {
            Email = "admin@dealora.demo",
            Password = "Integration-Test-Admin!"
        });

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        using var body = JsonDocument.Parse(await login.Content.ReadAsStringAsync());
        var token = body.RootElement.GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.GetAsync("/api/v1/admin/overview");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SwaggerDocumentsBearerAuthenticationAndPublicExceptions()
    {
        using var factory = new DealoraApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        Assert.True(root.GetProperty("components").GetProperty("securitySchemes").TryGetProperty("Bearer", out _));

        var paths = root.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/v1/admin/overview").GetProperty("get").TryGetProperty("security", out _));
        Assert.False(paths.GetProperty("/api/v1/categories").GetProperty("get").TryGetProperty("security", out _));
    }

    [Fact]
    public async Task DevelopmentLoginEndpointIsRateLimited()
    {
        using var factory = new DealoraApiFactory();
        using var client = factory.CreateClient();

        HttpResponseMessage? last = null;
        for (var attempt = 0; attempt < 11; attempt++)
        {
            last?.Dispose();
            last = await client.PostAsJsonAsync("/api/v1/demo/login", new
            {
                Email = "not-a-user@dealora.test",
                Password = "incorrect"
            });
        }

        using (last)
        {
            Assert.Equal((HttpStatusCode)429, last!.StatusCode);
        }
    }
}

internal sealed class DealoraApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"dealora-security-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Provider"] = "Sqlite",
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={_databasePath}",
                ["Authentication:DemoSigningKey"] = "integration-test-signing-key-at-least-32-bytes-long",
                ["Authentication:VendorSigningKey"] = "integration-test-vendor-signing-key-at-least-32-bytes",
                ["DemoAuth:AdminPassword"] = "Integration-Test-Admin!",
                ["DemoAuth:VendorPassword"] = "Integration-Test-Vendor!",
                ["Cors:AllowedOrigins:0"] = "http://localhost:4200"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            try { File.Delete(_databasePath); }
            catch (IOException) { }
        }
    }
}
