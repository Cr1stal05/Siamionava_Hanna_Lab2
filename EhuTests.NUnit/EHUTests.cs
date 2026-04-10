using EhuTests.NUnit.Core;
using EhuTests.NUnit.Pages;
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace EhuTests.NUnit
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class EHUTests
    {
        private IPage _page;
        private HomePage _homePage;
        private AboutPage _aboutPage;
        private ContactPage _contactPage;
        private SearchResultsPage _searchResultsPage;

        [OneTimeSetUp]
        public static async Task OneTimeSetup()
        {
            await PlaywrightSingleton.Instance.InitializeAsync();
        }

        [SetUp]
        public async Task Setup()
        {
            _page = await PlaywrightSingleton.Instance.NewPageAsync();
            _homePage = PageFactory.GetPage<HomePage>(_page);
            _aboutPage = PageFactory.GetPage<AboutPage>(_page);
            _contactPage = PageFactory.GetPage<ContactPage>(_page);
            _searchResultsPage = PageFactory.GetPage<SearchResultsPage>(_page);
        }

        [TearDown]
        public async Task Teardown()
        {
            await _page.CloseAsync();
        }

        [OneTimeTearDown]
        public static async Task OneTimeTearDown()
        {
            await PlaywrightSingleton.Instance.CloseAsync();
        }

        [Test, Category("Smoke")]
        public async Task VerifyAboutEhuPageNavigation()
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.ClickAboutAsync();
            await _aboutPage.WaitForNetworkIdleAsync();
            await _aboutPage.WaitForTitleVisibleAsync();

            Assert.That(await _aboutPage.GetUrlAsync(), Does.Match("https://(en\\.ehu\\.lt|en\\.ehuniversity\\.lt)/about/?"));
            var title = await _aboutPage.GetTitleTextAsync();
            Assert.That(title, Does.Contain("About").IgnoreCase);
        }

        [Test, Category("Search")]
        [TestCase("study programs")]
        [TestCase("admission")]
        [TestCase("scholarship")]
        public async Task SearchTest(string searchQuery)
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.OpenSearchAsync();
            await _homePage.SearchAsync(searchQuery);
            await _searchResultsPage.WaitForNetworkIdleAsync();

            if (await _searchResultsPage.IsNoResultsMessagePresentAsync())
            {
                Assert.Warn($"Ничего не найдено для '{searchQuery}'");
                return;
            }

            var firstWord = searchQuery.Split(' ')[0];
            bool found = await _searchResultsPage.HasAnyLinkContainingTextAsync(firstWord);
            Assert.That(found, Is.True, $"Нет ссылок, содержащих '{firstWord}'");
        }

        [Test, Category("Smoke")]
        public async Task VerifyLanguageSwitchToLithuanian()
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.SwitchLanguageToLithuanianAsync();
            await _homePage.WaitForNetworkIdleAsync();

            var url = await _homePage.GetUrlAsync();
            Assert.That(url.StartsWith("https://lt.ehu.lt/") || url.StartsWith("https://lt.ehuniversity.lt/"), Is.True);
            var bodyText = await _page.TextContentAsync("body");
            Assert.That(bodyText, Does.Contain("Apie").Or.Contains("Naujienos").Or.Contains("Kontaktai"));
        }

        [Test, Category("Regression")]
        public async Task VerifyContactInformationDisplayed()
        {
            await _contactPage.GotoAsync("https://en.ehu.lt/contact/");
            await _contactPage.WaitForNetworkIdleAsync();

            var pageText = await _contactPage.GetPageTextAsync();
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
                Assert.That(pageText, Does.Contain(expected), $"Не найден контакт: {expected}");
            }
        }
    }
}
