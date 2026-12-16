using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using WorkSync.Test.Pages;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Tests;

[TestFixture]
public class Z_EmployeeManagementTests : PageTest
{
    private EmployeeManagementPage _staffPage = null!;

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        IgnoreHTTPSErrors = true
    };

    [SetUp]
    public async Task SetUp()
    {
        _staffPage = new EmployeeManagementPage(Page, TestConfig.BaseUrl);
        await _staffPage.LoginAsManagerAsync(TestConfig.EmployeeEmail, TestConfig.EmployeePassword);
        await _staffPage.GotoEmployeeManagementAsync();
    }

    [Test]
    public async Task TC25_EmployeeManagementPage_DisplaysHeadingAndDirectoryTable()
    {
        await Expect(_staffPage.PageHeading).ToBeVisibleAsync();
        await Expect(_staffPage.EmployeeTable).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC26_EmployeeDirectory_DisplaysEmployeeRowWithEmail()
    {
        await Expect(_staffPage.EmployeeRows.First).ToBeVisibleAsync();
        await Expect(_staffPage.EmployeeRows.First).ToContainTextAsync("@");
    }

    [Test]
    public async Task TC27_EmployeeManagementPage_DisplaysSummaryCards()
    {
        await Expect(_staffPage.SummaryGrid).ToBeVisibleAsync();
        await Expect(_staffPage.SummaryGrid).ToContainTextAsync("Total Employees");
        await Expect(_staffPage.SummaryGrid).ToContainTextAsync("Active Employees");
    }

    [Test]
    public async Task TC28_EmployeeDirectory_DisplaysDepartmentAndStatus()
    {
        var firstRow = _staffPage.EmployeeRows.First;
        await Expect(firstRow).ToBeVisibleAsync();
        await Expect(firstRow.Locator(".employee-department")).Not.ToBeEmptyAsync();
        await Expect(firstRow.Locator(".employee-status-badge")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC29_EmployeeDirectory_DisplaysRecordCountFooter()
    {
        await Expect(_staffPage.DirectoryFooter).ToBeVisibleAsync();
        await Expect(_staffPage.DirectoryFooter).ToContainTextAsync("WorkSync Employee Directory");
    }
}