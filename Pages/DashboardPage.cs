using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

/// <summary>
/// Dashboard page for OrangeHRM application
/// </summary>
public class DashboardPage : BasePage
{
    // Selectors
    private const string DashboardHeaderSelector = ".oxd-topbar-header";
    private const string AdminMenuItemSelector = "[href*='/admin/viewAdminModule']";
    private const string AdminMenuItemAlternativeSelector = "a:has-text('Admin')";
    private const string UserWelcomeMessageSelector = ".oxd-userdropdown-name";
    private const string DashboardContentSelector = ".orangehrm-container";

    public DashboardPage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Check if dashboard is displayed
    /// </summary>
    public async Task<bool> IsDashboardDisplayed()
    {
        Log("📍 Checking if dashboard is displayed...");
        try
        {
            var isHeaderVisible = await IsVisible(DashboardHeaderSelector);
            if (isHeaderVisible)
            {
                Log("✓ Dashboard is displayed and user is logged in");
                return true;
            }
            return false;
        }
        catch
        {
            Log("✘ Dashboard not visible");
            return false;
        }
    }

    /// <summary>
    /// Navigate to Admin section
    /// </summary>
    public async Task NavigateToAdmin()
    {
        Log("📍 Navigating to Admin section...");
        try
        {
            // Try primary selector
            if (await IsVisible(AdminMenuItemSelector))
            {
                await Click(AdminMenuItemSelector);
                Log("✓ Admin link clicked via primary selector");
            }
            else
            {
                // Try alternative selector
                Log("⚠️ Admin link not found with primary selector, trying alternatives");
                await Click(AdminMenuItemAlternativeSelector);
                Log("✓ Admin link clicked via alternative");
            }
            
            await Delay(1000);
            await WaitForPageLoad();
        }
        catch (Exception ex)
        {
            Log($"⚠️ Error navigating to admin: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Wait for URL pattern
    /// </summary>
    public async Task WaitForURL(string urlPattern, int timeout = 15000)
    {
        Log($"⏳ Waiting for URL pattern: {urlPattern}");
        await Page.WaitForURLAsync(new Regex(urlPattern), new PageWaitForURLOptions { Timeout = timeout });
        Log("✓ Page navigated");
    }

    /// <summary>
    /// Get user welcome message
    /// </summary>
    public async Task<string?> GetUserWelcomeMessage()
    {
        try
        {
            return await GetText(UserWelcomeMessageSelector);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Log out from application
    /// </summary>
    public async Task Logout()
    {
        Log("🚪 Logging out...");
        try
        {
            // Click user dropdown
            await Click(".oxd-userdropdown-tab");
            await Delay(500);
            
            // Click logout
            await Click("a:has-text('Logout')");
            Log("✓ Logged out successfully");
        }
        catch (Exception ex)
        {
            Log($"⚠️ Error logging out: {ex.Message}");
        }
    }
}
