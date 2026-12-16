using Microsoft.Playwright;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Pages
{
    public class OvertimePage
    {
        private readonly IPage _page;

        public OvertimePage(IPage page)
        {
            _page = page;
        }

        public ILocator Form => _page.Locator("#overtimeForm");
        public ILocator OvertimeDateInput => _page.Locator("#overtimeDate");
        public ILocator StartTimeInput => _page.Locator("#startTime");
        public ILocator EndTimeInput => _page.Locator("#endTime");
        public ILocator OvertimeDuration => _page.Locator("#overtimeDuration");
        public ILocator ReasonTextarea => _page.Locator("#overtimeReason");
        public ILocator CharacterCount => _page.Locator("#overtimeCharacterCount");
        private ILocator SubmitButton => _page.Locator("#overtimeForm button[type='submit']");
        private ILocator ResetButton => _page.Locator("#overtimeForm button[type='reset']");
        public ILocator SubmitModal => _page.Locator("#overtimeSubmitModal");
        private ILocator ConfirmSubmitButton => _page.Locator("#confirmOvertimeSubmit");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.OvertimePath}");
            await Assertions.Expect(Form).ToBeVisibleAsync();
            await Assertions.Expect(OvertimeDateInput).ToBeVisibleAsync();
        }

        public async Task FillOvertimeFormAsync(
            string overtimeDate,
            string startTime,
            string endTime,
            string reason)
        {
            if (!string.IsNullOrEmpty(overtimeDate))
                await OvertimeDateInput.FillAsync(overtimeDate);

            if (!string.IsNullOrEmpty(startTime))
                await StartTimeInput.FillAsync(startTime);

            if (!string.IsNullOrEmpty(endTime))
                await EndTimeInput.FillAsync(endTime);

            if (!string.IsNullOrEmpty(reason))
                await ReasonTextarea.FillAsync(reason);
        }

        public async Task SubmitFormAsync()
        {
            await SubmitButton.ClickAsync();
        }

        public async Task ConfirmSubmitAsync()
        {
            await Assertions.Expect(SubmitModal).ToBeVisibleAsync();
            await ConfirmSubmitButton.ClickAsync();
        }

        public async Task ClearFormAsync()
        {
            await ResetButton.ClickAsync();
        }
    }
}