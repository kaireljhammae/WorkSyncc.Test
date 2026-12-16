using Microsoft.Playwright;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Pages
{
    public class UndertimePage
    {
        private readonly IPage _page;

        public UndertimePage(IPage page)
        {
            _page = page;
        }

        public ILocator Form => _page.Locator("#undertimeForm");
        public ILocator UndertimeTypeSelect => _page.Locator("#undertimeType");
        public ILocator UndertimeDateInput => _page.Locator("#undertimeDate");
        public ILocator StartTimeInput => _page.Locator("#startTime");
        public ILocator EndTimeInput => _page.Locator("#endTime");
        public ILocator UndertimeDuration => _page.Locator("#undertimeDuration");
        public ILocator ReasonTextarea => _page.Locator("#reason");
        public ILocator CharacterCount => _page.Locator("#undertimeCharacterCount");
        private ILocator SubmitButton => _page.Locator("#undertimeForm button[type='submit']");
        private ILocator ResetButton => _page.Locator("#undertimeForm button[type='reset']");
        public ILocator SubmitModal => _page.Locator("#undertimeSubmitModal");
        private ILocator ConfirmSubmitButton => _page.Locator("#confirmUndertimeSubmit");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.UndertimePath}");
            await Assertions.Expect(Form).ToBeVisibleAsync();
            await Assertions.Expect(UndertimeTypeSelect).ToBeVisibleAsync();
        }

        public async Task FillUndertimeFormAsync(
            string undertimeType,
            string undertimeDate,
            string startTime,
            string endTime,
            string reason)
        {
            if (!string.IsNullOrEmpty(undertimeType))
            {
                await SelectUndertimeTypeAsync(undertimeType);
            }

            if (!string.IsNullOrEmpty(undertimeDate))
                await UndertimeDateInput.FillAsync(undertimeDate);

            if (!string.IsNullOrEmpty(startTime))
                await StartTimeInput.FillAsync(startTime);

            if (!string.IsNullOrEmpty(endTime))
                await EndTimeInput.FillAsync(endTime);

            if (!string.IsNullOrEmpty(reason))
                await ReasonTextarea.FillAsync(reason);
        }

        private async Task SelectUndertimeTypeAsync(string undertimeType)
        {
            var options = UndertimeTypeSelect.Locator("option");
            await Assertions.Expect(options).Not.ToHaveCountAsync(0);

            try
            {
                await UndertimeTypeSelect.SelectOptionAsync(
                    new SelectOptionValue { Label = undertimeType },
                    new LocatorSelectOptionOptions { Timeout = 5000 }
                );
                return;
            }
            catch
            {
                // Fall back to matching by option value
            }

            try
            {
                await UndertimeTypeSelect.SelectOptionAsync(
                    new SelectOptionValue { Value = undertimeType },
                    new LocatorSelectOptionOptions { Timeout = 5000 }
                );
                return;
            }
            catch
            {
                var optionTexts = await options.AllInnerTextsAsync();
                throw new Exception(
                    $"Could not select undertimeType '{undertimeType}' in #undertimeType. Available options: [{string.Join(", ", optionTexts.Select(t => t.Trim()))}]"
                );
            }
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