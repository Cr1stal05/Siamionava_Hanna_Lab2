using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using EhuTests.NUnit.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.StepDefinitions
{
    [Binding]
    public class EHUJourneySteps
    {
        private readonly ScenarioContext _context;
        private HomePage _homePage;
        private AboutPage _aboutPage;
        private ContactPage _contactPage;
        private SearchResultsPage _searchPage;
        private IPage _page;

        public EHUJourneySteps(ScenarioContext context)
        {
            _context = context;
            _homePage = _context["homePage"] as HomePage;
            _aboutPage = _context["aboutPage"] as AboutPage;
            _contactPage = _context["contactPage"] as ContactPage;
            _searchPage = _context["searchResultsPage"] as SearchResultsPage;
            _page = _context["page"] as IPage;
        }

        [Given(@"I open the homepage ""(.*)""")]
        public async Task GivenIOpenHomepage(string url)
        {
            await _homePage.GotoAsync(url);
            await _homePage.WaitForNetworkIdleAsync();
        }

        [When(@"I go to the ""(.*)"" section")]
        public async Task WhenIGoToSection(string section)
        {
            if (section == "About")
            {
                await _homePage.ClickAboutAsync();
                await _aboutPage.WaitForNetworkIdleAsync();
                await _aboutPage.WaitForTitleVisibleAsync();
            }
        }

        [Then(@"the page title contains ""(.*)""")]
        public async Task ThenPageTitleContains(string text)
        {
            var title = await _aboutPage.GetTitleTextAsync();
            Assert.That(title, Does.Contain(text).IgnoreCase);
        }

        [When(@"I return to the homepage")]
        public async Task WhenIReturnToHomepage()
        {
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.WaitForNetworkIdleAsync();
        }

        [When(@"I open the search")]
        public async Task WhenIOpenSearch()
        {
            await _homePage.OpenSearchAsync();
        }

        [When(@"I search for ""(.*)""")]
        public async Task WhenISearchFor(string query)
        {
            await _homePage.SearchAsync(query);
            await _searchPage.WaitForNetworkIdleAsync();
        }

        [Then(@"the resulting URL contains ""(.*)""")]
        public async Task ThenResultingURLContains(string expected)
        {
            string query = expected.Replace("/?s=", "").Replace("+", " ");
            bool contains = await _searchPage.UrlContainsQueryAsync(query);
            Assert.That(contains, Is.True);
        }

        [When(@"I switch the language to Lithuanian")]
        public async Task WhenISwitchLanguageToLithuanian()
        {
            await _homePage.SwitchLanguageToLithuanianAsync();
            await _homePage.WaitForNetworkIdleAsync();
        }

        [Then(@"the URL starts with ""(.*)""")]
        public async Task ThenURLStartsWith(string prefix)
        {
            var url = await _homePage.GetUrlAsync();
            Assert.That(url.StartsWith(prefix), Is.True, $"URL '{url}' does not start with '{prefix}'");
        }

        [When(@"I go to the contact page ""(.*)""")]
        public async Task WhenIGoToContactPage(string url)
        {
            await _contactPage.GotoAsync(url);
            await _contactPage.WaitForNetworkIdleAsync();
        }

        [Then(@"the contact information includes email and phone numbers")]
        public async Task ThenContactInformationIncludesEmailAndPhoneNumbers()
        {
            var pageText = await _contactPage.GetPageTextAsync();

            Assert.That(pageText, Does.Contain("franciskscarynacr@gmail.com"), "Email not found");
            Assert.That(pageText, Does.Contain("+370 68 771365"), "Phone number +370 68 771365 not found");
            Assert.That(pageText, Does.Contain("+375 29 5781488"), "Phone number +375 29 5781488 not found");
        }
    }
}
