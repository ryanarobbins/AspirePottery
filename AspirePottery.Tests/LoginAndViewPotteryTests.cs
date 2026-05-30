using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace AspirePottery.Tests;

/// <summary>
/// End-to-end tests that spin up the full Aspire application (ApiService + Web)
/// and drive a real browser via Playwright.
///
/// Prerequisites — run once after cloning:
///   dotnet build
///   pwsh AspirePottery.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
/// </summary>
public class LoginAndViewPotteryTests : IAsyncLifetime
{
    private DistributedApplication? _app;
    private string _webBaseUrl = string.Empty;

    // -------------------------------------------------------------------------
    // Lifecycle: start / stop the full Aspire app around the test class
    // -------------------------------------------------------------------------

    public async Task InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.AspirePottery_AppHost>();

        // Use isolated SQLite files so tests don't interfere with dev data
        appHost.Configuration["ConnectionStrings:pottery-db"] = "Data Source=test-pottery.db";
        appHost.Configuration["ConnectionStrings:identity-db"] = "Data Source=test-identity.db";

        _app = await appHost.BuildAsync();
        await _app.StartAsync();

        // Wait until both services report Running before proceeding
        var notifications = _app.Services
            .GetRequiredService<ResourceNotificationService>();

        await Task.WhenAll(
            notifications.WaitForResourceAsync("apiservice", KnownResourceStates.Running),
            notifications.WaitForResourceAsync("webfrontend", KnownResourceStates.Running));

        // Derive the web base URL from the running app
        var httpClient = _app.CreateHttpClient("webfrontend");
        _webBaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/');
    }

    public async Task DisposeAsync()
    {
        if (_app is not null)
            await _app.DisposeAsync();

        // Clean up isolated test databases
        foreach (var file in new[] { "test-pottery.db", "test-identity.db" })
        {
            if (File.Exists(file)) File.Delete(file);
        }
    }

    // -------------------------------------------------------------------------
    // Tests
    // -------------------------------------------------------------------------

    [Fact]
    public async Task CanLoginWithDemoUserAndViewPotteryList()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var headless = config.GetValue<bool>("PlaywrightOptions:Headless");
        var slowMo   = config.GetValue<int>("PlaywrightOptions:SlowMo");

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = headless,
            SlowMo = slowMo
        });

        var page = await browser.NewPageAsync();

        // 1. Navigate to login page
        await page.GotoAsync($"{_webBaseUrl}/account/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // 2. Fill in demo credentials and submit
        await page.FillAsync("input[name='Input.Email']", "demo@clayandfirestudio.com");
        await page.FillAsync("input[name='Input.Password']", "demo123");
        await page.ClickAsync("button[type='submit']");

        // 3. Should redirect to home after login — wait for navigation to settle
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // 4. Navigate to the pottery list
        await page.GotoAsync($"{_webBaseUrl}/pottery");

        // 5. Wait for Blazor's interactive render to populate the page
        await page.WaitForSelectorAsync("h1:has-text('Pottery Inventory')");

        // 6. Verify the seeded pottery items are shown
        var rowCount = await page.Locator("table tbody tr").CountAsync();
        Assert.True(rowCount > 0, $"Expected at least one pottery item in the list but found {rowCount} rows.");
    }
}
