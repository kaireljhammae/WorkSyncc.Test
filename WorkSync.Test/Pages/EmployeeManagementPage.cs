using Microsoft.Playwright;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Pages;

public class EmployeeManagementPage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    public EmployeeManagementPage(IPage page, string baseUrl = TestConfig.BaseUrl)
    {
        _page = page;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public ILocator PageHeading =>
        _page.GetByRole(AriaRole.Heading, new() { Name = "Employee Management" });

    public ILocator SummaryGrid =>
        _page.Locator(".employee-summary-grid");

    public ILocator EmployeeTable =>
        _page.Locator("table.employee-directory-table");

    public ILocator EmployeeRows =>
        _page.Locator("table.employee-directory-table tbody tr");

    public ILocator DirectoryFooter =>
        _page.Locator(".employee-directory-footer");

    public async Task LoginAsManagerAsync(string email, string password)
    {
        await _page.GotoAsync($"{_baseUrl}{TestConfig.LoginPath}?role=Manager", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        await _page.Locator("#email").FillAsync(email);
        await _page.Locator("#password").FillAsync(password);
        await _page.Locator("button.login-btn").ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    public async Task GotoEmployeeManagementAsync()
    {
        await _page.GotoAsync($"{_baseUrl}/Manager/EmployeeManagement", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
    }

    public ILocator RowByText(string text) =>
        EmployeeRows.Filter(new LocatorFilterOptions { HasTextString = text });
}