using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using WorkSync.Test.Pages;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Tests
{
    [TestFixture]
    public class LeaveRequestTests : PageTest
    {
        public override BrowserNewContextOptions ContextOptions()
        {
            return new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            };
        }

        [SetUp]
        public async Task SignInBeforeEachTest()
        {
            await Page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.LoginPath}");
            await Page.Locator("input[name='email']").FillAsync(TestConfig.EmployeeEmail);
            await Page.Locator("input[name='password']").FillAsync(TestConfig.EmployeePassword);
            await Page.Locator("button[type='submit']").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        [TestCaseSource(typeof(LeaveRequestTestData), nameof(LeaveRequestTestData.LeaveRequestCases))]
        public async Task VerifyLeaveRequest(
            string caseName,
            string leaveType,
            string startDate,
            string endDate,
            string reason,
            bool isValidationExpected,
            string? invalidField,
            string? expectedMessage)
        {
            var leaveRequestPage = new LeaveRequestPage(Page);
            await leaveRequestPage.NavigateAsync();
            await leaveRequestPage.FillLeaveRequestFormAsync(leaveType, startDate, endDate, reason);
            await leaveRequestPage.SubmitFormAsync();

            if (isValidationExpected)
            {
                await Expect(leaveRequestPage.SubmitConfirmModal).ToBeHiddenAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.LeaveRequestPath, RegexOptions.IgnoreCase));

                if (invalidField == "reason" && !string.IsNullOrEmpty(reason))
                {
                    var actualReason = await leaveRequestPage.ReasonTextarea.InputValueAsync();
                    Assert.That(actualReason.Length, Is.LessThan(10), $"[{caseName}] Expected reason to be under 10 characters.");
                }
                else if (!string.IsNullOrEmpty(invalidField))
                {
                    var targetLocator = invalidField switch
                    {
                        "leaveType" => leaveRequestPage.LeaveTypeSelect,
                        "startDate" => leaveRequestPage.StartDateInput,
                        "endDate" => leaveRequestPage.EndDateInput,
                        _ => leaveRequestPage.ReasonTextarea
                    };

                    var actualValue = await targetLocator.InputValueAsync();
                    Assert.That(string.IsNullOrWhiteSpace(actualValue), Is.True, $"[{caseName}] Expected {invalidField} to be empty.");
                }
            }
            else
            {
                await leaveRequestPage.ConfirmSubmitAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.MyRequestsPath, RegexOptions.IgnoreCase));
                await Expect(Page.Locator("body")).ToContainTextAsync(
                    expectedMessage ?? leaveType,
                    new LocatorAssertionsToContainTextOptions { IgnoreCase = true }
                );
            }
        }

        [Test]
        public async Task TC07_ClearFormResetsFields()
        {
            var leaveRequestPage = new LeaveRequestPage(Page);
            await leaveRequestPage.NavigateAsync();
            await leaveRequestPage.FillLeaveRequestFormAsync(
                "Vacation Leave",
                "2027-01-15",
                "2027-01-16",
                "Planning a short vacation."
            );

            await leaveRequestPage.ClearFormAsync();

            await Expect(leaveRequestPage.LeaveTypeSelect).ToHaveValueAsync("");
            await Expect(leaveRequestPage.StartDateInput).ToHaveValueAsync("");
            await Expect(leaveRequestPage.EndDateInput).ToHaveValueAsync("");
            await Expect(leaveRequestPage.ReasonTextarea).ToHaveValueAsync("");
            await Expect(leaveRequestPage.CharacterCount).ToHaveTextAsync("0");
        }
    }
}