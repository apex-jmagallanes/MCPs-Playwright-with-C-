using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

/// <summary>
/// Admin page for user management in OrangeHRM
/// </summary>
public class AdminPage : BasePage
{
    // Selectors
    private const string AddButtonSelector = "button:has-text('Add')";
    private const string SaveButtonSelector = "button:has-text('Save')";
    private const string UserRoleSelectSelector = ".oxd-select-wrapper";
    private const string StatusSelectSelector = ".oxd-select-wrapper:nth-of-type(2)";
    private const string EmployeeNameFieldSelector = "input[placeholder='Type for hints...']";
    private const string UsernameInputSelector = ".orangehrm-card-container input.oxd-input";
    private const string PasswordInputSelector = "input[type='password']";
    private const string SearchUsernameFieldSelector = ".oxd-table-filter input.oxd-input";
    private const string SearchButtonSelector = ".oxd-form-actions button[type='submit']";
    private const string UserTableRowSelector = ".oxd-table-body .oxd-table-row";
    private const string UserTableCellSelector = ".oxd-table-cell";
    private const string SuccessMessageSelector = ".oxd-toast--success";
    private const string SelectOptionSelector = ".oxd-select-option";
    private const string SelectOptionTextSelector = ".oxd-select-text--active";

    public AdminPage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Check if Admin page is visible
    /// </summary>
    public async Task<bool> IsAdminPageVisible()
    {
        return await IsVisible(".oxd-topbar-header-title >> text=Admin");
    }

    /// <summary>
    /// Check if user form is displayed
    /// </summary>
    public async Task<bool> IsUserFormDisplayed()
    {
        return await IsVisible("input[name='username']");
    }

    /// <summary>
    /// Click Add button
    /// </summary>
    public async Task ClickAddButton()
    {
        Log("📍 Clicking Add button...");
        await WaitForElement(AddButtonSelector, WaitTimeoutMedium);
        await Click(AddButtonSelector);
        await Delay(1000);
        Log("✓ Add button clicked, form loaded");
    }

    /// <summary>
    /// Select user role from dropdown
    /// </summary>
    public async Task SelectUserRole(string role)
    {
        Log($"📍 Selecting user role: {role}");
        var selectWrapper = Page.Locator(UserRoleSelectSelector).First;
        await selectWrapper.ClickAsync();
        await Delay(1000);

        // Try multiple approaches to find and click the option
        try
        {
            // First approach: Direct text match
            var option = Page.Locator($".oxd-select-option:text-is('{role}')");
            var count = await option.CountAsync();
            
            if (count > 0)
            {
                await option.First.ClickAsync();
            }
            else
            {
                // Second approach: Partial text match
                var partialOption = Page.Locator($".oxd-select-option >> text={role}").First;
                await partialOption.ClickAsync();
            }
        }
        catch
        {
            // Third approach: Get all options and find by exact match
            var allOptions = await Page.Locator(".oxd-select-option").AllAsync();
            foreach (var opt in allOptions)
            {
                var text = await opt.TextContentAsync();
                if (text?.Trim() == role)
                {
                    await opt.ClickAsync();
                    break;
                }
            }
        }

        await Delay(500);
        Log($"✓ User role selected: {role}");
    }

    /// <summary>
    /// Select status from dropdown
    /// </summary>
    public async Task SelectStatus(string status)
    {
        Log($"📍 Selecting status: {status}");
        var selectWrappers = await Page.Locator(UserRoleSelectSelector).AllAsync();
        
        if (selectWrappers.Count > 1)
        {
            await selectWrappers[1].ClickAsync();
            await Delay(1000);

            // Try multiple approaches to find and click the option
            try
            {
                // First approach: Direct text match
                var option = Page.Locator($".oxd-select-option:text-is('{status}')");
                var count = await option.CountAsync();
                
                if (count > 0)
                {
                    await option.First.ClickAsync();
                }
                else
                {
                    // Second approach: Partial text match
                    var partialOption = Page.Locator($".oxd-select-option >> text={status}").First;
                    await partialOption.ClickAsync();
                }
            }
            catch
            {
                // Third approach: Get all options and find by exact match
                var allOptions = await Page.Locator(".oxd-select-option").AllAsync();
                foreach (var opt in allOptions)
                {
                    var text = await opt.TextContentAsync();
                    if (text?.Trim() == status)
                    {
                        await opt.ClickAsync();
                        break;
                    }
                }
            }

            await Delay(500);
            Log($"✓ Status selected: {status}");
        }
    }

    /// <summary>
    /// Select employee from autocomplete
    /// </summary>
    public async Task SelectEmployee(string employeeName)
    {
        Log($"📍 Selecting employee: {employeeName}");
        await WaitForElement(EmployeeNameFieldSelector, WaitTimeoutMedium);
        await Fill(EmployeeNameFieldSelector, employeeName);
        await Delay(1000);

        // Click on the suggestion
        var suggestion = Page.Locator($".oxd-autocomplete-option:text('{employeeName}')").First;
        try
        {
            await suggestion.ClickAsync();
            await Delay(500);
            Log($"✓ Employee selected: {employeeName}");
        }
        catch
        {
            Log($"⚠️ Could not select employee, might be pre-filled");
        }
    }

    /// <summary>
    /// Fill user creation form
    /// </summary>
    public async Task FillUserCreationForm(UserData userData)
    {
        Log("📝 Starting form fill with admin user data");
        
        await SelectUserRole(userData.Role);
        await SelectStatus(userData.Status);
        await SelectEmployee(userData.Employee);
        
        await Delay(1000);
        Log("⏳ Waiting for form fields to render...");
        
        // Fill username
        Log($"📍 Entering username: {userData.Username}");
        var inputs = await Page.Locator(UsernameInputSelector).AllAsync();
        if (inputs.Count > 0)
        {
            await inputs[0].FillAsync(userData.Username);
            Log("✓ Username entered");
        }

        // Fill password
        Log("📍 Entering password");
        await Fill(PasswordInputSelector, userData.Password);
        Log("✓ Password entered");
        Log("✓ Form fill completed");
    }

    /// <summary>
    /// Click Save button
    /// </summary>
    public async Task ClickSaveButton()
    {
        Log("📍 Clicking Save button...");
        await WaitForElement(SaveButtonSelector, WaitTimeoutMedium);
        await Click(SaveButtonSelector);
        Log("✓ Save button clicked");
        await Delay(1500);
    }

    /// <summary>
    /// Get success message
    /// </summary>
    public async Task<string?> GetSuccessMessage()
    {
        Log("📍 Waiting for success message...");
        try
        {
            await WaitForElement(SuccessMessageSelector, 5000);
            var message = await GetText(SuccessMessageSelector);
            Log($"✓ Success message received: {message}");
            return message;
        }
        catch
        {
            Log("⚠️ Success message not found");
            return null;
        }
    }

    /// <summary>
    /// Search for user by username
    /// </summary>
    public async Task SearchByUsername(string username)
    {
        Log($"🔍 Searching for user: {username}");
        
        // Wait for page load
        Log("  ⏳ Waiting for admin list page to fully load...");
        try
        {
            await Task.WhenAny(
                Page.WaitForLoadStateAsync(LoadState.NetworkIdle),
                Task.Delay(5000)
            );
        }
        catch { }
        
        await Delay(WaitTimeoutShort);

        // Wait for search input
        Log("  ⏳ Waiting for table filter search input...");
        await WaitForElement(SearchUsernameFieldSelector, WaitTimeoutLong);
        await Delay(500);

        // Clear and fill search field
        Log("  📝 Filling username field in table filter...");
        await Fill(SearchUsernameFieldSelector, "");
        await Delay(300);
        await Fill(SearchUsernameFieldSelector, username);
        Log($"  ✓ Entered username: {username}");

        // Click search button
        Log("  🔘 Clicking search button...");
        await WaitForElement(SearchButtonSelector, WaitTimeoutLong);
        await Click(SearchButtonSelector);
        Log("  ✓ Clicked search button");

        // Wait for results
        Log("  ⏳ Waiting for search results to appear...");
        await Delay(WaitTimeoutMedium);

        try
        {
            var rows = await Page.Locator(UserTableRowSelector).AllAsync();
            if (rows.Count > 0)
            {
                Log("  ✓ Results loaded");
            }
            else
            {
                Log("  ℹ️ Search completed with 0 results");
            }
        }
        catch
        {
            Log("  ⚠️ Could not verify results");
        }
    }

    /// <summary>
    /// Get count of search results
    /// </summary>
    public async Task<int> GetSearchResultsCount()
    {
        var rows = await Page.Locator(UserTableRowSelector).AllAsync();
        Log($"  ℹ️ Found {rows.Count} row(s) in table");
        return rows.Count;
    }

    /// <summary>
    /// Find user in results
    /// </summary>
    public async Task<UserResult?> FindUserInResults(string username)
    {
        try
        {
            Log("  🔄 Scrolling to table section...");
            await Page.EvaluateAsync(@"
                const tableBody = document.querySelector('.oxd-table-body');
                if (tableBody) tableBody.scrollIntoView({ behavior: 'smooth', block: 'center' });
            ");
            await Delay(1000);

            var rows = await Page.Locator(UserTableRowSelector).AllAsync();
            Log($"  ℹ️ Total rows to search: {rows.Count}");

            for (int i = 0; i < rows.Count; i++)
            {
                var cells = await rows[i].Locator(UserTableCellSelector).AllAsync();
                
                if (cells.Count >= 2)
                {
                    var usernameCell = await cells[1].TextContentAsync();
                    if (usernameCell?.Trim() == username)
                    {
                        Log($"  ✓ Found user at row {i + 1}");
                        return new UserResult { Row = rows[i], Cells = cells, RowIndex = i };
                    }
                }
            }

            Log($"  ✘ User \"{username}\" not found in any row");
        }
        catch (Exception ex)
        {
            Log($"  ⚠️ Error finding user in results: {ex.Message}");
        }

        return null;
    }

    /// <summary>
    /// Click delete button for user
    /// </summary>
    public async Task ClickDeleteButtonForUser(UserResult userResult)
    {
        Log("🗑️ Clicking delete button for user...");
        
        if (userResult?.Cells == null || userResult.Cells.Count < 6)
        {
            throw new InvalidOperationException("Invalid user row object");
        }

        // The action cell is the last cell
        var actionCell = userResult.Cells[userResult.Cells.Count - 1];
        var deleteButton = actionCell.Locator("button").First;

        await deleteButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = WaitTimeoutLong });
        await Delay(500);
        await deleteButton.ClickAsync();
        Log("✓ Delete button clicked");
    }

    /// <summary>
    /// Confirm delete action
    /// </summary>
    public async Task ConfirmDelete()
    {
        Log("✓ Confirming delete action...");

        var confirmButton = Page.Locator("button:has-text('Yes'), button:has-text('Delete'), button:has-text('Ok')").First;
        await confirmButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = WaitTimeoutLong });
        await Delay(300);
        await confirmButton.ClickAsync();

        Log("✓ Delete confirmed");
        await Delay(2000);
    }

    /// <summary>
    /// Click edit button for user
    /// </summary>
    public async Task ClickEditButtonForUser(UserResult userResult)
    {
        Log("📝 Clicking edit button for user...");

        if (userResult?.Cells == null || userResult.Cells.Count < 6)
        {
            throw new InvalidOperationException("Invalid user row object");
        }

        var actionCell = userResult.Cells[userResult.Cells.Count - 1];
        var editButton = actionCell.Locator("button").Nth(1); // Second button is edit

        await editButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = WaitTimeoutLong });
        await Delay(500);
        await editButton.ClickAsync();
        Log("✓ Edit button clicked");

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Delay(WaitTimeoutMedium);
    }

    /// <summary>
    /// Update username on edit form
    /// </summary>
    public async Task UpdateUsername(string newUsername)
    {
        Log($"📝 Updating username to: {newUsername}");

        await WaitForElement(".orangehrm-card-container", WaitTimeoutLong);
        await Delay(1000);

        var inputs = await Page.Locator(".orangehrm-card-container input").AllAsync();

        if (inputs.Count < 2)
        {
            throw new InvalidOperationException($"Expected at least 2 input fields, found {inputs.Count}");
        }

        var usernameInput = inputs[1];
        await usernameInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = WaitTimeoutLong });
        await Delay(500);

        await usernameInput.FillAsync("");
        await Delay(300);
        await usernameInput.FillAsync(newUsername);
        await Delay(500);

        Log($"✓ Username updated to: {newUsername}");
    }

    /// <summary>
    /// Change user status on edit form
    /// </summary>
    public async Task ChangeUserStatus(string newStatus)
    {
        Log($"📝 Changing user status to: {newStatus}");

        var selectWrappers = await Page.Locator(UserRoleSelectSelector).AllAsync();

        if (selectWrappers.Count < 2)
        {
            throw new InvalidOperationException("Not enough select wrappers found on edit form");
        }

        var statusSelect = selectWrappers[1];
        await statusSelect.ClickAsync();
        await Delay(WaitTimeoutShort);

        var option = Page.Locator($".oxd-select-option:text('{newStatus}')").First;
        await option.ClickAsync();
        await Delay(500);

        Log($"✓ Status changed to: {newStatus}");
    }

    /// <summary>
    /// Complete edit user workflow
    /// </summary>
    public async Task EditUserForm(string newUsername, string newStatus)
    {
        Log("📋 Starting edit user form fill...");

        await UpdateUsername(newUsername);
        await Delay(500);

        await ChangeUserStatus(newStatus);
        await Delay(500);

        Log("✓ Edit form fill completed");
    }

    /// <summary>
    /// Verify user in results
    /// </summary>
    public async Task<Dictionary<string, string>?> VerifyUserInResults(string username, Dictionary<string, string> expectedDetails)
    {
        Log($"\n✓ Verifying user in results: {username}");

        var userResult = await FindUserInResults(username);

        if (userResult == null)
        {
            Log($"  ✘ User not found in search results: {username}");
            return null;
        }

        var userDetails = await ExtractUserDetails(userResult.Cells);
        Log("  ✓ User found in search results!");
        Log($"    - Username: {userDetails["username"]}");
        Log($"    - User Role: {userDetails["role"]}");
        Log($"    - Employee Name: {userDetails["employee"]}");
        Log($"    - Status: {userDetails["status"]}");

        return userDetails;
    }

    /// <summary>
    /// Extract user details from table row
    /// </summary>
    public async Task<Dictionary<string, string>> ExtractUserDetails(IReadOnlyList<ILocator> cells)
    {
        var details = new Dictionary<string, string>();

        if (cells.Count >= 2)
        {
            var text = await cells[1].TextContentAsync();
            details["username"] = text?.Trim() ?? "";
        }
        if (cells.Count >= 3)
        {
            var text = await cells[2].TextContentAsync();
            details["role"] = text?.Trim() ?? "";
        }
        if (cells.Count >= 4)
        {
            var text = await cells[3].TextContentAsync();
            details["employee"] = text?.Trim() ?? "";
        }
        if (cells.Count >= 5)
        {
            var text = await cells[4].TextContentAsync();
            details["status"] = text?.Trim() ?? "";
        }

        return details;
    }
}

/// <summary>
/// User data class
/// </summary>
public class UserData
{
    public string Role { get; set; } = "Admin";
    public string Status { get; set; } = "Enabled";
    public string Employee { get; set; } = "Peter";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "TestPass@123";
}

/// <summary>
/// User result from search
/// </summary>
public class UserResult
{
    public ILocator? Row { get; set; }
    public IReadOnlyList<ILocator>? Cells { get; set; }
    public int RowIndex { get; set; }
}
