using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests.Fixtures;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests;

/// <summary>
/// Base test class with browser setup and teardown
/// </summary>
[TestFixture]
public abstract class BaseTest
{
    protected IPlaywright? Playwright;
    protected IBrowser? Browser;
    protected IPage? Page;

    protected LoginPage? LoginPage;
    protected DashboardPage? DashboardPage;
    protected AdminPage? AdminPage;

    [SetUp]
    public async Task Setup()
    {
        // Install playwright browsers if needed
        var exitCode = Microsoft.Playwright.Program.Main(new[] { "install", "chromium" });
        
        // Create playwright instance
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        
        // Launch browser
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false, // Change to true for headless mode
            SlowMo = 100      // Slow down operations for visibility
        });

        // Create page
        Page = await Browser.NewPageAsync();

        // Set default timeouts
        Page.SetDefaultTimeout(90000);
        Page.SetDefaultNavigationTimeout(90000);

        // Initialize page objects
        LoginPage = new LoginPage(Page);
        DashboardPage = new DashboardPage(Page);
        AdminPage = new AdminPage(Page);

        Console.WriteLine("\n✅ Test setup completed\n");
    }

    [TearDown]
    public async Task Teardown()
    {
        if (Page != null)
        {
            await Page.CloseAsync();
        }

        if (Browser != null)
        {
            await Browser.CloseAsync();
        }

        if (Playwright != null)
        {
            Playwright.Dispose();
        }

        Console.WriteLine("\n✅ Test cleanup completed\n");
    }
}
