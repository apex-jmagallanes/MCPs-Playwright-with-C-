# Setup and Installation Guide

## Prerequisites for C# Playwright Framework

Before running the tests, ensure you have the following installed:

### 1. .NET SDK 8.0 or Higher

Download and install from: https://dotnet.microsoft.com/download

**Verify Installation:**
```bash
dotnet --version
```

Should output: `8.0.x` or higher

### 2. Visual Studio Code (Optional but Recommended)

Extensions to install:
- C# Dev Kit (Microsoft)
- Playwright Test for VSCode (Microsoft)
- C# (powered by OmniSharp)

### 3. Visual Studio 2022 (Alternative to VS Code)

Community Edition is free: https://visualstudio.microsoft.com/vs/community/

## Installation Steps

### Step 1: Restore NuGet Dependencies

```bash
cd PlaywrightCSharpFramework
dotnet restore
```

### Step 2: Build the Project

```bash
dotnet build
```

This will:
- Restore dependencies
- Compile the C# code
- Validate the project structure
- Install Playwright browsers automatically

### Step 3: Run Tests

```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --logger "console;verbosity=detailed"

# Run specific category
dotnet test --filter "Category=Login"

# Run headless (no browser window)
# Edit BaseTest.cs: Headless = true
dotnet test
```

## Project Structure

```
PlaywrightCSharpFramework/
├── Pages/                          # Page Object Model classes
│   ├── BasePage.cs                # Base class with common methods
│   ├── LoginPage.cs               # Login page object
│   ├── DashboardPage.cs           # Dashboard page object
│   └── AdminPage.cs               # Admin user management page
├── Fixtures/
│   └── TestData.cs                # Test data and configuration
├── Tests/
│   ├── BaseTest.cs                # Base test class (setup/teardown)
│   └── OrangeHRMTests.cs          # Test scenarios (5 scenarios)
├── PlaywrightTests.csproj         # Project file with dependencies
├── appsettings.json               # Configuration file
├── .env                           # Environment variables
├── .gitignore                     # Git ignore rules
└── README.md                      # Documentation
```

## Test Scenarios Included

| # | Scenario | Type | Duration |
|---|----------|------|----------|
| 1 | Successful Login | Login | ~7 sec |
| 2 | Failed Login | Login | ~15 sec |
| 3 | Create Admin User | Admin | ~50 sec |
| 4 | Edit Admin User | Admin | ~90 sec |
| 5 | Delete Admin User | Admin | ~60 sec |

**Total Suite Runtime**: ~4 minutes

## Key Features

### Strong Typing
```csharp
// UserData class with type safety
public class UserData
{
    public string Role { get; set; } = "Admin";
    public string Status { get; set; } = "Enabled";
    public string Username { get; set; } = "";
}
```

### Async/Await Pattern
```csharp
// All methods are async
public async Task Login(string username, string password)
{
    await EnterUsername(username);
    await EnterPassword(password);
    await ClickLoginButton();
}
```

### Page Object Model
```csharp
// Clean separation of concerns
LoginPage loginPage = new LoginPage(page);
DashboardPage dashboardPage = new DashboardPage(page);
AdminPage adminPage = new AdminPage(page);

await loginPage.Login("Admin", "admin123");
await dashboardPage.NavigateToAdmin();
await adminPage.CreateUser(userData);
```

### Centralized Configuration
```csharp
// TestData class with environment support
public static class TestData
{
    public static string Username => GetEnv("TEST_USERNAME", "Admin");
    public static string GenerateUsername() => $"TestUser_{DateTime.Now.Ticks}";
}
```

## Configuration

### Environment Variables (.env)

```
TEST_USERNAME=Admin
TEST_PASSWORD=admin123
BROWSER_TYPE=chromium
HEADLESS=false
SLOW_MO=100
DEFAULT_TIMEOUT=90000
```

### Application Settings (appsettings.json)

```json
{
  "testSettings": {
    "baseUrl": "https://opensource-demo.orangehrmlive.com/",
    "username": "Admin",
    "password": "admin123"
  }
}
```

## Troubleshooting

### "No .NET SDKs were found"
- Download and install .NET SDK 8.0+
- Restart terminal after installation
- Run `dotnet --version` to verify

### Playwright browser installation fails
```bash
# Manual browser installation
dotnet tool install --global Microsoft.Playwright.CLI
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Tests timeout
- Increase timeout in `BaseTest.cs`:
```csharp
Page.SetDefaultTimeout(120000); // 120 seconds
```

### Selectors not found
- Verify selectors using browser DevTools
- Add delays: `await AdminPage.Delay(1000);`
- Check for dynamic content loading

## Running in CI/CD

### GitHub Actions Example

```yaml
name: Playwright Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore
      - run: dotnet build
      - run: dotnet test --logger "console;verbosity=detailed"
```

## Advantages of C# Implementation

✅ **Strong Typing** - Compile-time error detection
✅ **Performance** - Faster than JavaScript for large test suites
✅ **Enterprise Ready** - Suitable for large organizations
✅ **IDE Support** - Excellent IntelliSense in Visual Studio
✅ **Async Native** - Built-in async/await support
✅ **Dependency Injection** - Easy to implement and test
✅ **NUnit Framework** - Mature test framework with great features

## Next Steps

1. ✅ Download .NET SDK 8.0+
2. ✅ Open project in VS Code or Visual Studio
3. ✅ Run `dotnet restore`
4. ✅ Run `dotnet test`
5. ✅ Extend with more page objects and tests

## Support Resources

- [Playwright C# Docs](https://playwright.dev/dotnet/)
- [NUnit Documentation](https://docs.nunit.org/)
- [C# Async/Await](https://docs.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
- [OrangeHRM Demo](https://opensource-demo.orangehrmlive.com/)

---

**Framework Version**: 1.0  
**Playwright**: 1.45.0  
**.NET**: 8.0+  
**Test Framework**: NUnit 4.1.0
