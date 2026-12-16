using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using WorkSync.Test.Pages;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Tests
{
    [TestFixture]
    public class OvertimeTests : PageTest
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

        [TestCaseSource(typeof(OvertimeTestData), nameof(OvertimeTestData.OvertimeCases))]
        public async Task VerifyOvertimeRequest(
            string caseName,
            string overtimeDate,
            string startTime,
            string endTime,
            string reason,
            bool isValidationExpected,
            string? invalidField)
        {
            var overtimePage = new OvertimePage(Page);
            await overtimePage.NavigateAsync();
            await overtimePage.FillOvertimeFormAsync(overtimeDate, startTime, endTime, reason);
            await overtimePage.SubmitFormAsync();

            if (isValidationExpected)
            {
                await Expect(overtimePage.SubmitModal).ToBeHiddenAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.OvertimePath, RegexOptions.IgnoreCase));

                if (invalidField == "reason" && !string.IsNullOrEmpty(reason))
                {
                    var actualReason = await overtimePage.ReasonTextarea.InputValueAsync();
                    Assert.That(actualReason.Length, Is.LessThan(10), $"[{caseName}] Expected reason to be under 10 characters.");
                }
                else if (caseName == "TC12_EndTimeBeforeOrEqualStartTime")
                {
                    var actualStart = await overtimePage.StartTimeInput.InputValueAsync();
                    var actualEnd = await overtimePage.EndTimeInput.InputValueAsync();
                    Assert.That(TimeSpan.Parse(actualEnd), Is.LessThanOrEqualTo(TimeSpan.Parse(actualStart)), $"[{caseName}] Expected end time to be earlier than or equal to start time.");
                }
                else if (!string.IsNullOrEmpty(invalidField))
                {
                    var targetLocator = invalidField switch
                    {
                        "overtimeDate" => overtimePage.OvertimeDateInput,
                        "startTime" => overtimePage.StartTimeInput,
                        "endTime" => overtimePage.EndTimeInput,
                        _ => overtimePage.ReasonTextarea
                    };

                    var actualValue = await targetLocator.InputValueAsync();
                    Assert.That(string.IsNullOrWhiteSpace(actualValue), Is.True, $"[{caseName}] Expected {invalidField} to be empty.");
                }
            }
            else
            {
                await overtimePage.ConfirmSubmitAsync();
                await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                var expectedRegex = new Regex(TestConfig.MyRequestsPath, RegexOptions.IgnoreCase);
                if (!expectedRegex.IsMatch(Page.Url))
                {
                    var pageAlerts = await Page.Locator(".alert, .validation-summary-errors, .field-validation-error, .text-danger")
                        .AllInnerTextsAsync();
                    var cleanAlerts = string.Join(" | ", pageAlerts.Select(a => a.Trim()).Where(a => !string.IsNullOrWhiteSpace(a)).Distinct());

                    throw new AssertionException(
                        $"[{caseName}] Expected URL matching '{TestConfig.MyRequestsPath}', but current URL is '{Page.Url}'. Visible messages: [{cleanAlerts}]"
                    );
                }

                await Expect(Page.Locator("body")).ToContainTextAsync(
                    "Overtime",
                    new LocatorAssertionsToContainTextOptions { IgnoreCase = true }
                );
            }
        }

        [Test]
        public async Task TC15_ClearOvertimeFormResetsFields()
        {
            var overtimePage = new OvertimePage(Page);
            await overtimePage.NavigateAsync();
            await overtimePage.FillOvertimeFormAsync(
                DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"),
                "18:00",
                "20:00",
                "Need extra time to finish sprint deliverables."
            );

            await overtimePage.ClearFormAsync();

            await Expect(overtimePage.OvertimeDateInput).ToHaveValueAsync("");
            await Expect(overtimePage.StartTimeInput).ToHaveValueAsync("");
            await Expect(overtimePage.EndTimeInput).ToHaveValueAsync("");
            await Expect(overtimePage.ReasonTextarea).ToHaveValueAsync("");
            await Expect(overtimePage.CharacterCount).ToHaveTextAsync("0");
        }
    }
}