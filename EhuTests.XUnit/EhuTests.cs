using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;
using Patterns.Core;
using Patterns.Pages;

namespace EhuTests.XUnit
{
    [Collection("Playwright collection")]
    public class EhuTests : IAsyncLifetime
    {
        private IPage _page;
        private HomePage _homePage;
        private AboutPage _aboutPage;
        private ContactPage _contactPage;
        private SearchResultsPage _searchResultsPage;

        public async Task InitializeAsync()
        {
            _page = await PlaywrightSingleton.Instance.NewPageAsync();
            _homePage = PageFactory.GetPage<HomePage>(_page);
            _aboutPage = PageFactory.GetPage<AboutPage>(_page);
            _contactPage = PageFactory.GetPage<ContactPage>(_page);
            _searchResultsPage = PageFactory.GetPage<SearchResultsPage>(_page);
        }

        public async Task DisposeAsync() => await _page.CloseAsync();

        [Fact, Trait("Category", "Smoke")]
        public async Task VerifyAboutEhuPageNavigation()
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.ClickAboutAsync();
            await _aboutPage.WaitForNetworkIdleAsync();
            await _aboutPage.WaitForTitleVisibleAsync();

            Assert.Equal("https://en.ehuniversity.lt/about/", await _aboutPage.GetUrlAsync());
        }

        [Theory, Trait("Category", "Search")]
        [InlineData("study programs")]
        [InlineData("admission")]
        [InlineData("scholarship")]
        public async Task SearchTest(string searchQuery)
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.OpenSearchAsync();
            await _homePage.SearchAsync(searchQuery);
            await _searchResultsPage.WaitForNetworkIdleAsync();

            Assert.True(await _searchResultsPage.UrlContainsQueryAsync(searchQuery));
            var firstWord = searchQuery.Split(' ')[0];
            Assert.True(await _searchResultsPage.HasAnyLinkContainingTextAsync(firstWord));
        }

        [Fact, Trait("Category", "Smoke")]
        public async Task VerifyLanguageSwitchToLithuanian()
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.SwitchLanguageToLithuanianAsync();
            await _homePage.WaitForNetworkIdleAsync();

            Assert.StartsWith("https://lt.ehuniversity.lt/", await _homePage.GetUrlAsync());
        }

        [Fact, Trait("Category", "Regression")]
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
                Assert.Contains(expected, pageText);
        }
    }
}
