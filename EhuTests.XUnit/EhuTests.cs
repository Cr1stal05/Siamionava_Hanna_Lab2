using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace EhuTests.XUnit
{
    public class EhuTests : IAsyncLifetime
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 100,
                Args = new[] { "--disable-blink-features=AutomationControlled" }
            });

            var context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
            });
            _page = await context.NewPageAsync();
            _page.SetDefaultNavigationTimeout(30000);
        }

        public async Task DisposeAsync()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Fact, Trait("Category", "Smoke")]
        public async Task VerifyAboutEhuPageNavigation()
        {
            await _page.GotoAsync("https://en.ehu.lt/");
            await _page.GetByRole(AriaRole.Link, new() { Name = "About" }).ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await _page.WaitForSelectorAsync("h1", new() { State = WaitForSelectorState.Visible, Timeout = 10000 });

            Assert.Equal("https://en.ehuniversity.lt/about/", _page.Url);
        }

        [Theory, Trait("Category", "Search")]
        [InlineData("study programs")]
        [InlineData("admission")]
        [InlineData("scholarship")]
        public async Task SearchTest(string searchQuery)
        {
            await _page.GotoAsync("https://en.ehu.lt/");
            await _page.ClickAsync(".header-search");

            var searchInput = _page.Locator("input[name='s']");
            await searchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await searchInput.FillAsync(searchQuery);
            await searchInput.PressAsync("Enter");

            string expectedUrlPart = $"/?s={searchQuery.Replace(" ", "+")}";
            await _page.WaitForURLAsync(url => url.Contains(expectedUrlPart), new() { Timeout = 10000 });
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            Assert.Contains(expectedUrlPart, _page.Url);

            var links = await _page.Locator("a").AllAsync();
            bool hasRelevantLink = false;
            foreach (var link in links)
            {
                var text = await link.TextContentAsync();
                if (text != null && text.Contains(searchQuery.Split(' ')[0], StringComparison.OrdinalIgnoreCase))
                {
                    hasRelevantLink = true;
                    break;
                }
            }
            Assert.True(hasRelevantLink, $"No links with '{searchQuery}' found.");
        }

        [Fact, Trait("Category", "Smoke")]
        public async Task VerifyLanguageSwitchToLithuanian()
        {
            await _page.GotoAsync("https://en.ehu.lt/");
            await _page.Locator(".language-switcher a:has-text('en')").ClickAsync();

            var ltLink = _page.Locator(".language-switcher a:has-text('lt')");
            await ltLink.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await ltLink.ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            Assert.StartsWith("https://lt.ehuniversity.lt/", _page.Url);
        }

        [Fact, Trait("Category", "Regression")]
        public async Task VerifyContactInformationDisplayed()
        {
            await _page.GotoAsync("https://en.ehu.lt/contact/");

            var expectedTexts = new[]
            {
            "franciskscarynacr@gmail.com",
            "+370 68 771365",
            "+375 29 5781488",
            "Facebook",
            "Telegram",
            "VK"
        };

            var pageText = await _page.TextContentAsync("body");
            foreach (var expected in expectedTexts)
            {
                Assert.Contains(expected, pageText);
            }
        }
    }
}
