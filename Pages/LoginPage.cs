using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

/// <summary>
/// Login page for OrangeHRM application
/// </summary>
public class LoginPage : BasePage
{
    // Selectors
    private const string UsernameFieldSelector = "input[name='username']";
    private const string PasswordFieldSelector = "input[name='password']";
    private const string LoginButtonSelector = "button[type='submit']";
    private const string ErrorMessageSelector = ".oxd-alert-content";
    private const string LoginFormSelector = ".orangehrm-login-form";

    public LoginPage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Navigate to login page
    /// </summary>
    public async Task NavigateToLogin(string url = "https://opensource-demo.orangehrmlive.com/auth/login")
    {
        Log("📍 Navigating to login page...");
        await Page.GotoAsync(url);
        await WaitForElement(LoginFormSelector, WaitTimeoutMedium);
    }

    /// <summary>
    /// Enter username
    /// </summary>
    public async Task EnterUsername(string username)
    {
        Log("📝 Entering username...");
        await WaitForElement(UsernameFieldSelector, WaitTimeoutMedium);
        await Fill(UsernameFieldSelector, username);
        Log("✓ Username entered");
    }

    /// <summary>
    /// Enter password
    /// </summary>
    public async Task EnterPassword(string password)
    {
        Log("📝 Entering password...");
        await WaitForElement(PasswordFieldSelector, WaitTimeoutMedium);
        await Fill(PasswordFieldSelector, password);
        Log("✓ Password entered");
    }

    /// <summary>
    /// Click login button
    /// </summary>
    public async Task ClickLoginButton()
    {
        Log("🔘 Clicking login button...");
        await Click(LoginButtonSelector);
        Log("✓ Login button clicked");
        await Delay(1000);
    }

    /// <summary>
    /// Complete login workflow
    /// </summary>
    public async Task Login(string username, string password)
    {
        Log($"📍 Logging in with username: {username}");
        await EnterUsername(username);
        await EnterPassword(password);
        await ClickLoginButton();
        await Delay(2000);
    }

    /// <summary>
    /// Get error message
    /// </summary>
    public async Task<string?> GetErrorMessage()
    {
        try
        {
            await WaitForElement(ErrorMessageSelector, 3000);
            var errorText = await GetText(ErrorMessageSelector);
            Log($"⚠️ Error message: {errorText}");
            return errorText;
        }
        catch
        {
            Log("ℹ️ No error message found");
            return null;
        }
    }

    /// <summary>
    /// Check if login form is visible
    /// </summary>
    public async Task<bool> IsLoginFormVisible()
    {
        return await IsVisible(LoginFormSelector);
    }
}
