using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using WorkSync.Test.Pages;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Tests
{
    [TestFixture]
    public class UndertimeTests : PageTest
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

        [TestCaseSource(typeof(UndertimeTestData), nameof(UndertimeTestData.UndertimeCases))]
        public async Task VerifyUndertimeRequest(
            string caseName,
            string undertimeType,
            string undertimeDate,
            string startTime,
            string endTime,
            string reason,
            bool isValidationExpected,
            string? invalidField,
            string? expectedSuccessMessage)
        {
            var undertimePage = new UndertimePage(Page);
            await undertimePage.NavigateAsync();
            await undertimePage.FillUndertimeFormAsync(undertimeType, undertimeDate, startTime, endTime, reason);
            await undertimePage.SubmitFormAsync();

            if (isValidationExpected)
            {
                await Expect(undertimePage.SubmitModal).ToBeHiddenAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.UndertimePath, RegexOptions.IgnoreCase));

                if (invalidField == "reason" && !string.IsNullOrEmpty(reason))
                {
                    var actualReason = await undertimePage.ReasonTextarea.InputValueAsync();
                    Assert.That(actualReason.Length, Is.LessThan(10), $"[{caseName}] Expected reason to be under 10 characters.");
                }
                else if (caseName == "TC22_InvalidLateArrivalTimeOrder")
                {
                    var actualArrival = await undertimePage.StartTimeInput.InputValueAsync();
                    var scheduledTime = await undertimePage.EndTimeInput.InputValueAsync();
                    Assert.That(TimeSpan.Parse(actualArrival), Is.LessThanOrEqualTo(TimeSpan.Parse(scheduledTime)), $"[{caseName}] Expected actual arrival to be earlier than or equal to scheduled time.");
                }
                else if (!string.IsNullOrEmpty(invalidField))
                {
                    var targetLocator = invalidField switch
                    {
                        "undertimeType" => undertimePage.UndertimeTypeSelect,
                        "undertimeDate" => undertimePage.UndertimeDateInput,
                        "startTime" => undertimePage.StartTimeInput,
                        "endTime" => undertimePage.EndTimeInput,
                        _ => undertimePage.ReasonTextarea
                    };

                    var actualValue = await targetLocator.InputValueAsync();
                    Assert.That(string.IsNullOrWhiteSpace(actualValue), Is.True, $"[{caseName}] Expected {invalidField} to be empty.");
                }
            }
            else
            {
                await undertimePage.ConfirmSubmitAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.MyRequestsPath, RegexOptions.IgnoreCase));
                await Expect(Page.Locator("body")).ToContainTextAsync(
                    undertimeType,
                    new LocatorAssertionsToContainTextOptions { IgnoreCase = true }
                );
            }
        }

        [Test]
        public async Task TC24_ClearUndertimeFormResetsFields()
        {
            var undertimePage = new UndertimePage(Page);
            await undertimePage.NavigateAsync();
            await undertimePage.FillUndertimeFormAsync(
                "Late Arrival",
                DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"),
                "09:30",
                "08:00",
                "Morning medical appointment before work."
            );

            await undertimePage.ClearFormAsync();

            await Expect(undertimePage.UndertimeTypeSelect).ToHaveValueAsync("");
            await Expect(undertimePage.UndertimeDateInput).ToHaveValueAsync("");
            await Expect(undertimePage.StartTimeInput).ToHaveValueAsync("");
            await Expect(undertimePage.EndTimeInput).ToHaveValueAsync("");
            await Expect(undertimePage.ReasonTextarea).ToHaveValueAsync("");
            await Expect(undertimePage.CharacterCount).ToHaveTextAsync("0");
        }
    }
}