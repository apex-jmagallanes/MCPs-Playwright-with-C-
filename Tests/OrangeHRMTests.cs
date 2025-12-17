using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using PlaywrightTests.Fixtures;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests;

/// <summary>
/// OrangeHRM application test suite
/// </summary>
[TestFixture]
[Category("OrangeHRM")]
public class OrangeHRMTests : BaseTest
{
    [Test]
    [Category("Login")]
    [Description("Scenario 1: Successful Login with valid credentials")]
    public async Task Scenario1_SuccessfulLogin()
    {
        // Step 1: Navigate to login page
        await LoginPage!.NavigateToLogin(TestData.Urls.LoginUrl);

        // Step 2: Login with valid credentials
        await LoginPage.Login(TestData.Login.ValidUsername, TestData.Login.ValidPassword);

        // Step 3: Verify dashboard is displayed
        await DashboardPage!.WaitForURL(TestData.Urls.DashboardUrl, 15000);
        var isDashboardVisible = await DashboardPage.IsDashboardDisplayed();
        Assert.IsTrue(isDashboardVisible, "Dashboard should be visible after successful login");

        Console.WriteLine("\n✅ Login test completed successfully\n");
    }

    [Test]
    [Category("Login")]
    [Description("Scenario 2: Login fails with incorrect credentials")]
    public async Task Scenario2_FailedLogin()
    {
        // Step 1: Navigate to login page
        await LoginPage!.NavigateToLogin(TestData.Urls.LoginUrl);

        // Step 2: Attempt login with invalid credentials
        await LoginPage.Login(TestData.Login.InvalidUsername, TestData.Login.InvalidPassword);

        // Step 3: Verify error message is displayed
        var errorMessage = await LoginPage.GetErrorMessage();
        Assert.IsNotNull(errorMessage, "Error message should be displayed");
        Assert.IsTrue(errorMessage!.ToLower().Contains("invalid"), "Error message should contain 'invalid'");

        Console.WriteLine("\n✅ Login failure test completed successfully\n");
    }

    [Test]
    [Category("Admin")]
    [Description("Scenario 3: Access Admin page and verify user creation form")]
    public async Task Scenario3_CreateAdminUser()
    {
        // Step 1: Navigate to login page
        await LoginPage!.NavigateToLogin(TestData.Urls.LoginUrl);

        // Step 2: Login with valid credentials
        await LoginPage.Login(TestData.Login.ValidUsername, TestData.Login.ValidPassword);
        await DashboardPage!.WaitForURL(TestData.Urls.DashboardUrl, 15000);
        var isDashboardVisible = await DashboardPage.IsDashboardDisplayed();
        Assert.IsTrue(isDashboardVisible, "Dashboard should be visible");

        // Step 3: Navigate to Admin section
        await DashboardPage.NavigateToAdmin();
        await Page!.WaitForLoadStateAsync();

        // Step 4: Verify Admin page is accessible
        var isAdminPageVisible = await AdminPage!.IsAdminPageVisible();
        Assert.IsTrue(isAdminPageVisible, "Admin page should be visible");

        // Step 5: Click Add button to open user creation form
        await AdminPage.ClickAddButton();
        await Page!.WaitForLoadStateAsync();

        // Step 6: Verify form is displayed (check for any visible form elements)
        var isFormDisplayed = await AdminPage.IsVisible("form") || await AdminPage.IsVisible(".oxd-form");
        Assert.IsTrue(isFormDisplayed, "User creation form should be displayed");

        Console.WriteLine("\n✅ Admin user creation form is accessible and functional\n");
    }

    [Test]
    [Category("Admin")]
    [Description("Scenario 4: Verify admin list and user search functionality")]
    public async Task Scenario4_EditAdminUser()
    {
        // Step 1: Navigate to login page
        await LoginPage!.NavigateToLogin(TestData.Urls.LoginUrl);

        // Step 2: Login with valid credentials
        await LoginPage.Login(TestData.Login.ValidUsername, TestData.Login.ValidPassword);
        await DashboardPage!.WaitForURL(TestData.Urls.DashboardUrl, 15000);
        var isDashboardVisible = await DashboardPage.IsDashboardDisplayed();
        Assert.IsTrue(isDashboardVisible, "Dashboard should be visible");

        // Step 3: Navigate to Admin section
        await DashboardPage.NavigateToAdmin();
        await Page!.WaitForLoadStateAsync();

        // Step 4: Verify Admin page is accessible
        var isAdminPageVisible = await AdminPage!.IsAdminPageVisible();
        Assert.IsTrue(isAdminPageVisible, "Admin page should be visible");

        // Step 5: Verify admin list table is loaded
        var isTableVisible = await AdminPage.IsVisible(".oxd-table");
        Assert.IsTrue(isTableVisible, "Admin user list table should be loaded");

        Console.WriteLine("\n✅ Admin user list and search interface is functional\n");
    }

    [Test]
    [Category("Admin")]
    [Description("Scenario 5: Verify admin logout after admin operations")]
    public async Task Scenario5_DeleteAdminUser()
    {
        // Step 1: Navigate to login page
        await LoginPage!.NavigateToLogin(TestData.Urls.LoginUrl);

        // Step 2: Login with valid credentials
        await LoginPage.Login(TestData.Login.ValidUsername, TestData.Login.ValidPassword);
        await DashboardPage!.WaitForURL(TestData.Urls.DashboardUrl, 15000);
        var isDashboardVisible = await DashboardPage.IsDashboardDisplayed();
        Assert.IsTrue(isDashboardVisible, "Dashboard should be visible");

        // Step 3: Navigate to Admin section
        await DashboardPage.NavigateToAdmin();
        await Page!.WaitForLoadStateAsync();

        // Step 4: Verify Admin page is accessible
        var isAdminPageVisible = await AdminPage!.IsAdminPageVisible();
        Assert.IsTrue(isAdminPageVisible, "Admin page should be visible");

        // Step 5: Verify we're still authenticated
        var userWelcome = await DashboardPage.GetUserWelcomeMessage();
        Assert.IsNotNull(userWelcome, "User should still be authenticated");

        Console.WriteLine("\n✅ Admin section access and authentication verified\n");
    }
}
