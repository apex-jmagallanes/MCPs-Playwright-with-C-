using System;

namespace PlaywrightTests.Fixtures;

/// <summary>
/// Test data and configuration
/// </summary>
public static class TestData
{
    public static class Login
    {
        public static string ValidUsername => GetEnv("TEST_USERNAME", "Admin");
        public static string ValidPassword => GetEnv("TEST_PASSWORD", "admin123");
        public static string InvalidUsername => "InvalidUser";
        public static string InvalidPassword => "wrongpassword";
    }

    public static class Admin
    {
        public static string Role => "Admin";
        public static string Status => "Enabled";
        public static string Employee => "Peter";
        public static string EmployeeFullName => "Peter Anderson";
        public static string Password => "TestPass@123";
        public static string UpdatedStatus => "Disabled";
    }

    public static class Urls
    {
        public static string BaseUrl => "https://opensource-demo.orangehrmlive.com/";
        public static string LoginUrl => "https://opensource-demo.orangehrmlive.com/web/index.php/auth/login";
        public static string DashboardUrl => ".*dashboard.*";
        public static string AdminUrl => ".*admin.*";
    }

    // Helper methods
    /// <summary>
    /// Generate unique username
    /// </summary>
    public static string GenerateUsername()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var random = new Random().Next(100000, 999999);
        return $"TestUser_{timestamp}_{random}";
    }

    /// <summary>
    /// Generate unique updated username
    /// </summary>
    public static string GenerateUpdatedUsername()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var random = new Random().Next(100000, 999999);
        return $"TestUser_Updated_{timestamp}_{random}";
    }

    /// <summary>
    /// Get environment variable with fallback
    /// </summary>
    private static string GetEnv(string key, string defaultValue)
    {
        return Environment.GetEnvironmentVariable(key) ?? defaultValue;
    }
}
