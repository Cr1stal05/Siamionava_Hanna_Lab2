using Microsoft.Playwright;
using EhuTests.NUnit.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Pages
{
    public class HomePage : BasePage
    {
        private ILocator SearchButton => Page.Locator(".header-search, .header-search_link");
        private ILocator SearchInput => Page.Locator("input[name='s']");
        private ILocator LanguageSwitcherEn => Page.Locator(".language-switcher a:has-text('en')");
        private ILocator LanguageSwitcherLt => Page.Locator(".language-switcher a:has-text('lt')");
        private ILocator AboutLink => Page.GetByRole(AriaRole.Link, new() { Name = "About" });

        public async Task ClickAboutAsync()
        {
            await AboutLink.ClickAsync();
        }

        public async Task OpenSearchAsync()
        {
            await SearchButton.ClickAsync();
        }

        public async Task SearchAsync(string query)
        {
            await SearchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await SearchInput.FillAsync(query);
            await SearchInput.PressAsync("Enter");
        }

        public async Task SwitchLanguageToLithuanianAsync()
        {
            await LanguageSwitcherEn.ClickAsync();
            await LanguageSwitcherLt.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await LanguageSwitcherLt.ClickAsync();
        }
    }
}
