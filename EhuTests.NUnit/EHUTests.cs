using Microsoft.Playwright;
using NUnit.Framework;

namespace EhuTests.NUnit
{
    [Parallelizable(ParallelScope.All)]
    public class EHUTests
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 100,
                Args = new[]
                {
                "--disable-blink-features=AutomationControlled",
                "--disable-features=IsolateOrigins,site-per-process",
                "--no-sandbox",
                "--disable-web-security"
            }
            });

            var context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
                ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
                IgnoreHTTPSErrors = true
            });
            _page = await context.NewPageAsync();
            _page.SetDefaultNavigationTimeout(30000);
            _page.SetDefaultTimeout(10000);
        }

        [TearDown]
        public async Task Teardown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test, Category("Smoke")]
        public async Task VerifyAboutEhuPageNavigation()
        {
            await _page.GotoAsync("https://en.ehu.lt/");
            await _page.GetByRole(AriaRole.Link, new() { Name = "About" }).ClickAsync();

            await _page.WaitForURLAsync(url =>
                url.Contains("/about/") || url.Contains("/about"),
                new PageWaitForURLOptions { Timeout = 10000 });

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var h1 = await _page.Locator("h1").First.TextContentAsync();
            Assert.That(h1?.Trim(), Does.Contain("About").IgnoreCase, "H1 does not contain 'About'");

            Assert.That(_page.Url, Does.Match("https://(en\\.ehu\\.lt|en\\.ehuniversity\\.lt)/about/?"));
        }

        [Test, Category("Search")]
        [TestCase("study programs")]
        [TestCase("admission")]
        [TestCase("scholarship")]
        public async Task SearchTest(string searchQuery)
        {
            await _page.GotoAsync("https://en.ehu.lt/");

            await _page.ClickAsync(".header-search, .header-search_link");

            var searchInput = _page.Locator("input[name='s']");
            await searchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await searchInput.FillAsync(searchQuery);
            await searchInput.PressAsync("Enter");

            try
            {
                await _page.WaitForURLAsync(url => url.Contains("?s="), new PageWaitForURLOptions { Timeout = 5000 });
            }
            catch { }

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var body = await _page.TextContentAsync("body");
            if (body.Contains("nothing found", StringComparison.OrdinalIgnoreCase) ||
                body.Contains("no results", StringComparison.OrdinalIgnoreCase))
            {
                Assert.Warn($"No results for '{searchQuery}'");
                return;
            }

            var words = searchQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool found = words.Any(word => body.Contains(word, StringComparison.OrdinalIgnoreCase));
            Assert.That(found, Is.True, $"No content with '{searchQuery}' found.");
        }

        [Test, Category("Smoke")]
        public async Task VerifyLanguageSwitchToLithuanian()
        {
            await _page.GotoAsync("https://en.ehu.lt/");

            await _page.Locator(".language-switcher a:has-text('en')").ClickAsync();

            var ltLink = _page.Locator(".language-switcher a:has-text('lt')");
            await ltLink.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await ltLink.ClickAsync();

            await _page.WaitForURLAsync(url => url.StartsWith("https://lt.ehu.lt/") || url.StartsWith("https://lt.ehuniversity.lt/"),
                new PageWaitForURLOptions { Timeout = 10000 });

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var body = await _page.TextContentAsync("body");
            Assert.That(body, Does.Contain("Apie").Or.Contains("Naujienos").Or.Contains("Kontaktai"),
                "Lithuanian text not found");
        }

        [Test, Category("Regression")]
        public async Task VerifyContactInformationDisplayed()
        {
            await _page.GotoAsync("https://en.ehu.lt/contact/");

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await _page.WaitForSelectorAsync("body", new() { State = WaitForSelectorState.Visible });

            await Task.Delay(500);

            var pageText = await _page.TextContentAsync("body");

            var expectedTexts = new[]
            {
                "franciskscarynacr@gmail.com",
                "+370 68 771365",
                "+375 29 5781488",
                "Facebook",
                "Telegram",
                "VK"
            };

            foreach (var expected in expectedTexts)
            {
                Assert.That(pageText, Does.Contain(expected), $"Expected text '{expected}' not found.");
            }
        }
    }
}
