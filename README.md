# Playwright C# Automation Framework

A comprehensive test automation framework built with Playwright and C# (NUnit) for testing the OrangeHRM application.

## 📋 Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Running Tests](#running-tests)
- [Test Scenarios](#test-scenarios)
- [Page Object Model](#page-object-model)
- [Best Practices](#best-practices)

## 🎯 Features

- **Page Object Model (POM)** - Well-organized page classes for maintainability
- **NUnit Test Framework** - Structured test organization with categories and descriptions
- **Async/Await Pattern** - Native C# async support for non-blocking operations
- **Strong Typing** - Type-safe selectors and data objects
- **Comprehensive Logging** - Detailed console output for test tracking
- **Test Data Management** - Centralized test data and configuration
- **Error Handling** - Robust exception handling and retry logic

## 📁 Project Structure

```
PlaywrightCSharpFramework/
├── Pages/
│   ├── BasePage.cs          # Base class with common utilities
│   ├── LoginPage.cs         # Login page object
│   ├── DashboardPage.cs     # Dashboard page object
│   └── AdminPage.cs         # Admin management page object
├── Fixtures/
│   └── TestData.cs          # Test data and configuration
├── Tests/
│   ├── BaseTest.cs          # Base test class with setup/teardown
│   └── OrangeHRMTests.cs    # Test scenarios
├── PlaywrightTests.csproj   # Project file
├── appsettings.json         # Configuration settings
├── .env                     # Environment variables
└── README.md                # This file
```

## 📦 Prerequisites

- **.NET SDK 8.0** or higher ([Download](https://dotnet.microsoft.com/download))
- **Visual Studio Code** or **Visual Studio 2022** (optional but recommended)
- **Windows/Mac/Linux** - Cross-platform support

## 🔧 Installation

### 1. Clone or Create Project

The project is already created in this directory.

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Install Playwright Browsers

```bash
dotnet build
```

The first test run will automatically install required browsers.

## ⚙️ Configuration

### Environment Variables

Edit `.env` file to configure:

```
TEST_USERNAME=Admin
TEST_PASSWORD=admin123
BROWSER_TYPE=chromium
HEADLESS=false
SLOW_MO=100
```

### Application Settings

Modify `appsettings.json` for test settings:

```json
{
  "testSettings": {
    "baseUrl": "https://opensource-demo.orangehrmlive.com/",
    "username": "Admin",
    "password": "admin123"
  }
}
```

## 🧪 Running Tests

### Run All Tests

```bash
dotnet test
```

### Run Specific Test Category

```bash
# Run only Login tests
dotnet test --filter "Category=Login"

# Run only Admin tests
dotnet test --filter "Category=Admin"
```

### Run Specific Test

```bash
dotnet test --filter "Name~Scenario1_SuccessfulLogin"
```

### Run with Verbose Output

```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run Tests in Headless Mode

Edit `BaseTest.cs` and change:

```csharp
Headless = true, // Change to true
```

Or set environment variable:

```bash
$env:HEADLESS = "true"
dotnet test
```

## 📝 Test Scenarios

### Scenario 1: Successful Login
- **Test**: `Scenario1_SuccessfulLogin`
- **Category**: Login
- **Description**: Tests successful login with valid credentials
- **Expected Result**: Dashboard displays after login

### Scenario 2: Failed Login
- **Test**: `Scenario2_FailedLogin`
- **Category**: Login
- **Description**: Tests login failure with invalid credentials
- **Expected Result**: Error message displays

### Scenario 3: Create Admin User
- **Test**: `Scenario3_CreateAdminUser`
- **Category**: Admin
- **Description**: Creates a new admin user and verifies creation
- **Expected Result**: User appears in admin list with correct details

### Scenario 4: Edit Admin User
- **Test**: `Scenario4_EditAdminUser`
- **Category**: Admin
- **Description**: Creates user, edits username and status, verifies changes
- **Expected Result**: User details updated successfully

### Scenario 5: Delete Admin User
- **Test**: `Scenario5_DeleteAdminUser`
- **Category**: Admin
- **Description**: Creates user and deletes it with confirmation
- **Expected Result**: User deleted successfully

## 🏗️ Page Object Model

### BasePage

Base class containing common methods:

```csharp
public abstract class BasePage
{
    public async Task WaitForElement(string selector, int timeout = WaitTimeoutMedium)
    public async Task Click(string selector)
    public async Task Fill(string selector, string text)
    public async Task<string?> GetText(string selector)
    public async Task<bool> IsVisible(string selector)
    public async Task Delay(int milliseconds)
    public void Log(string message)
}
```

### LoginPage

Handles login operations:

```csharp
public class LoginPage : BasePage
{
    public async Task NavigateToLogin(string url)
    public async Task EnterUsername(string username)
    public async Task EnterPassword(string password)
    public async Task ClickLoginButton()
    public async Task Login(string username, string password)
    public async Task<string?> GetErrorMessage()
    public async Task<bool> IsLoginFormVisible()
}
```

### DashboardPage

Handles dashboard operations:

```csharp
public class DashboardPage : BasePage
{
    public async Task<bool> IsDashboardDisplayed()
    public async Task NavigateToAdmin()
    public async Task WaitForURL(string urlPattern, int timeout)
    public async Task<string?> GetUserWelcomeMessage()
    public async Task Logout()
}
```

### AdminPage

Handles admin user management:

```csharp
public class AdminPage : BasePage
{
    public async Task ClickAddButton()
    public async Task SelectUserRole(string role)
    public async Task SelectStatus(string status)
    public async Task SelectEmployee(string employeeName)
    public async Task FillUserCreationForm(UserData userData)
    public async Task ClickSaveButton()
    public async Task SearchByUsername(string username)
    public async Task<UserResult?> FindUserInResults(string username)
    public async Task ClickEditButtonForUser(UserResult userResult)
    public async Task ClickDeleteButtonForUser(UserResult userResult)
    public async Task ConfirmDelete()
    public async Task EditUserForm(string newUsername, string newStatus)
    public async Task<Dictionary<string, string>?> VerifyUserInResults(string username, Dictionary<string, string> expectedDetails)
}
```

## 📊 Wait Timeout Constants

```csharp
public const int WaitTimeoutShort = 3000;      // 3 seconds
public const int WaitTimeoutMedium = 5000;     // 5 seconds
public const int WaitTimeoutLong = 10000;      // 10 seconds
public const int WaitTimeoutExtraLong = 15000; // 15 seconds
```

## ✨ Best Practices

1. **Always Use Waits** - Don't assume elements are ready immediately
   ```csharp
   await AdminPage.WaitForElement(selector, BasePage.WaitTimeoutMedium);
   ```

2. **Unique Test Data** - Generate unique usernames per test
   ```csharp
   var testUsername = TestData.GenerateUsername();
   ```

3. **Descriptive Logging** - Use emojis and clear messages
   ```csharp
   Log("📍 Navigating to Admin section...");
   ```

4. **Error Handling** - Wrap risky operations in try-catch
   ```csharp
   try
   {
       await NavigateTo(url);
   }
   catch (Exception ex)
   {
       Log($"⚠️ Error: {ex.Message}");
   }
   ```

5. **Page Object Reusability** - Keep page objects focused on UI interaction, not test logic

6. **Assertion Clarity** - Use descriptive assertion messages
   ```csharp
   Assert.IsTrue(isDashboardVisible, "Dashboard should be visible after login");
   ```

## 🐛 Troubleshooting

### Browser Installation Issues

If Playwright browsers fail to install:

```bash
dotnet build
dotnet tool install --global Microsoft.Playwright.CLI
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Test Timeout Issues

Increase timeout in `BaseTest.cs`:

```csharp
Page.SetDefaultTimeout(120000); // 120 seconds
Page.SetDefaultNavigationTimeout(120000);
```

### Selector Not Found

1. Check the selector syntax in the page object
2. Use browser DevTools to verify the selector
3. Add additional wait time with `Delay()`

## 📚 Additional Resources

- [Playwright C# Documentation](https://playwright.dev/dotnet/)
- [NUnit Documentation](https://docs.nunit.org/)
- [Async/Await Guide](https://docs.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
- [OrangeHRM Demo Site](https://opensource-demo.orangehrmlive.com/)

## 📄 License

This project is provided as-is for educational and testing purposes.

## 👥 Contributing

Feel free to extend the framework by adding more page objects and test scenarios following the established patterns.

---

**Last Updated**: December 2025
**Framework Version**: 1.0
**Playwright Version**: 1.45.0
**.NET Version**: 8.0
