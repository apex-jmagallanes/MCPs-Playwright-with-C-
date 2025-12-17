using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

/// <summary>
/// Base page class containing common methods and utilities for all page objects
/// </summary>
public abstract class BasePage
{
    // Wait timeout constants
    public const int WaitTimeoutShort = 3000;      // 3 seconds
    public const int WaitTimeoutMedium = 5000;     // 5 seconds
    public const int WaitTimeoutLong = 10000;      // 10 seconds
    public const int WaitTimeoutExtraLong = 15000; // 15 seconds

    protected IPage Page { get; set; }

    protected BasePage(IPage page)
    {
        Page = page;
    }

    /// <summary>
    /// Wait for an element to be visible
    /// </summary>
    public async Task WaitForElement(string selector, int timeout = WaitTimeoutMedium)
    {
        await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { Timeout = timeout });
    }

    /// <summary>
    /// Click an element
    /// </summary>
    public async Task Click(string selector)
    {
        await Page.ClickAsync(selector);
    }

    /// <summary>
    /// Fill a text input field
    /// </summary>
    public async Task Fill(string selector, string text)
    {
        await Page.FillAsync(selector, text);
    }

    /// <summary>
    /// Get text content of an element
    /// </summary>
    public async Task<string?> GetText(string selector)
    {
        return await Page.TextContentAsync(selector);
    }

    /// <summary>
    /// Get input value
    /// </summary>
    public async Task<string?> GetInputValue(string selector)
    {
        return await Page.InputValueAsync(selector);
    }

    /// <summary>
    /// Check if element is visible
    /// </summary>
    public async Task<bool> IsVisible(string selector)
    {
        try
        {
            await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { Timeout = 2000 });
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Delay execution
    /// </summary>
    public async Task Delay(int milliseconds)
    {
        await Task.Delay(milliseconds);
    }

    /// <summary>
    /// Wait for page to load
    /// </summary>
    public async Task WaitForPageLoad(string loadState = "networkidle")
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Get all locators matching a selector
    /// </summary>
    public async Task<IReadOnlyList<ILocator>> GetAllLocators(string selector)
    {
        return await Page.Locator(selector).AllAsync();
    }

    /// <summary>
    /// Get locator for element
    /// </summary>
    public ILocator Locator(string selector)
    {
        return Page.Locator(selector);
    }

    /// <summary>
    /// Log a message to console
    /// </summary>
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
    }
}
