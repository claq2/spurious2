using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Microsoft.Playwright;

namespace Spurious2.PlaywrightTests;

public class Tests
{
    private DistributedApplication _app = null!;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    public string WebUrl { get; private set; } = string.Empty;

    [SetUp]
    public async Task Setup()
    {
        // 1. Start the Aspire AppHost
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Spurious2_AppHost>().ConfigureAwait(false);
        _app = await appHost.BuildAsync().ConfigureAwait(false);
        await _app.StartAsync().ConfigureAwait(false);

        // 2. Get the dynamic URL for your web resource
        WebUrl = _app.GetEndpoint("spurious2-webapp", "https").ToString();

        // 3. Launch Playwright
        _playwright = await Playwright.CreateAsync().ConfigureAwait(false);
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true }).ConfigureAwait(false);
    }

    [Test]
    public async Task Test1()
    {
        var page = await _browser.NewPageAsync().ConfigureAwait(false);
        await page.GotoAsync(WebUrl).ConfigureAwait(false);
        var title = await page.TitleAsync().ConfigureAwait(false);
        Assert.That(title, Is.Not.Empty);
    }
}
