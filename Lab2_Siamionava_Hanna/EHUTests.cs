using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Lab2_Siamionava_Hanna
{
    public class EHUTests
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IPage _page;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            _page = await _browser.NewPageAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test]
        public async Task VerifyAboutEhuPageNavigation()
        {
            await _page.GotoAsync("https://en.ehu.lt/");

            await _page.GetByRole(AriaRole.Link, new() { Name = "About" }).ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await _page.WaitForSelectorAsync("h1", new PageWaitForSelectorOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });

            Assert.That(_page.Url, Is.EqualTo("https://en.ehuniversity.lt/about/"));
        }

        [Test]
        public async Task VerifySearchFunctionality()
        {
            await _page.GotoAsync("https://en.ehu.lt/");

            await _page.ClickAsync(".header-search");

            var searchInput = _page.Locator("input[name='s']");
            await searchInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            await searchInput.FillAsync("study programs");

            await searchInput.PressAsync("Enter");

            await _page.WaitForURLAsync(url => url.Contains("/?s=study+programs"), new PageWaitForURLOptions { Timeout = 10000 });

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            Assert.That(_page.Url.Contains("/?s=study+programs"), Is.True, "URL does not contain search query");

            var links = await _page.Locator("a").AllAsync();
            bool hasRelevantLink = false;
            foreach (var link in links)
            {
                var text = await link.TextContentAsync();
                if (text != null && text.Contains("program", StringComparison.OrdinalIgnoreCase))
                {
                    hasRelevantLink = true;
                    break;
                }
            }
            Assert.That(hasRelevantLink, Is.True, "No links with 'study programs' found.");
        }

        [Test]
        public async Task VerifyLanguageSwitchToLithuanian()
        {
            await _page.GotoAsync("https://en.ehu.lt/");

            await _page.Locator(".language-switcher a:has-text('en')").ClickAsync();

            var ltLink = _page.Locator(".language-switcher a:has-text('lt')");
            await ltLink.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

            await ltLink.ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            Assert.That(_page.Url.StartsWith("https://lt.ehuniversity.lt/"), Is.True,
                "URL does not start with Lithuanian version");
        }

        [Test]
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
                Assert.That(pageText.Contains(expected), Is.True, $"Expected text '{expected}' not found.");
            }
        }
    }
}
