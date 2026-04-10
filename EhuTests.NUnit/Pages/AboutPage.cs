using Microsoft.Playwright;
using EhuTests.NUnit.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Pages
{
    public class AboutPage : BasePage
    {
        private ILocator Title => Page.Locator("h1");

        public async Task<string> GetTitleTextAsync() => await Title.First.TextContentAsync();
        public async Task WaitForTitleVisibleAsync() => await Title.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
    }
}
