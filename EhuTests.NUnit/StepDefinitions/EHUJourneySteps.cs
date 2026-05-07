using Allure.Net.Commons.Attributes;
using EhuTests.NUnit.Logging;
using EhuTests.NUnit.Pages;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using Reqnroll;
using Serilog;
using Shouldly;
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
        private ILogger _logger => LoggerConfig.Logger;

        public EHUJourneySteps(ScenarioContext context)
        {
            _context = context;
            _homePage = _context["homePage"] as HomePage;
            _aboutPage = _context["aboutPage"] as AboutPage;
            _contactPage = _context["contactPage"] as ContactPage;
            _searchPage = _context["searchResultsPage"] as SearchResultsPage;
        }

        [Given(@"I open the homepage ""(.*)""")]
        public async Task GivenIOpenHomepage(string url)
        {
            _logger.Information($"Opening homepage: {url}");
            await _homePage.GotoAsync(url);
            await _homePage.WaitForNetworkIdleAsync();
            _logger.Debug("Homepage loaded successfully");
        }

        [When(@"I go to the ""(.*)"" section")]
        public async Task WhenIGoToSection(string section)
        {
            _logger.Information($"Navigating to section: {section}");
            if (section == "About")
            {
                await _homePage.ClickAboutAsync();
                await _aboutPage.WaitForNetworkIdleAsync();
                await _aboutPage.WaitForTitleVisibleAsync();
                _logger.Debug("About page loaded");
            }
        }

        [Then(@"the page title contains ""(.*)""")]
        [AllureStep("Verify page title contains '{text}'")]
        public async Task ThenPageTitleContains(string text)
        {
            var title = await _aboutPage.GetTitleTextAsync();
            _logger.Debug($"Checking page title: '{title}' contains '{text}'");

            title.ShouldContain(text, Case.Insensitive);
            _logger.Information($"Title verification passed: '{title}' contains '{text}'");
        }

        [When(@"I return to the homepage")]
        public async Task WhenIReturnToHomepage()
        {
            _logger.Information("Returning to homepage");
            await _homePage.GotoAsync("https://en.ehu.lt/");
            await _homePage.WaitForNetworkIdleAsync();
        }

        [When(@"I open the search")]
        public async Task WhenIOpenSearch()
        {
            _logger.Information("Opening search");
            await _homePage.OpenSearchAsync();
        }

        [When(@"I search for ""(.*)""")]
        public async Task WhenISearchFor(string query)
        {
            _logger.Information($"Searching for: {query}");
            await _homePage.SearchAsync(query);
            await _searchPage.WaitForNetworkIdleAsync();
        }

        [Then(@"the resulting URL contains ""(.*)""")]
        [AllureStep("Verify URL contains '{expected}'")]
        public async Task ThenResultingURLContains(string expected)
        {
            string query = expected.Replace("/?s=", "").Replace("+", " ");
            _logger.Debug($"Checking URL contains query: {query}");

            bool contains = await _searchPage.UrlContainsQueryAsync(query);

            contains.ShouldBeTrue($"URL should contain '{expected}'");
            _logger.Information($"URL verification passed: contains '{expected}'");
        }

        [When(@"I switch the language to Lithuanian")]
        public async Task WhenISwitchLanguageToLithuanian()
        {
            _logger.Information("Switching language to Lithuanian");
            await _homePage.SwitchLanguageToLithuanianAsync();
            await _homePage.WaitForNetworkIdleAsync();
        }

        [Then(@"the URL starts with ""(.*)""")]
        [AllureStep("Verify URL starts with '{prefix}'")]
        public async Task ThenURLStartsWith(string prefix)
        {
            var url = await _homePage.GetUrlAsync();
            _logger.Debug($"Checking URL: '{url}' starts with '{prefix}'");

            url.ShouldStartWith(prefix);
            _logger.Information($"URL verification passed: '{url}' starts with '{prefix}'");
        }

        [When(@"I go to the contact page ""(.*)""")]
        public async Task WhenIGoToContactPage(string url)
        {
            _logger.Information($"Navigating to contact page: {url}");
            await _contactPage.GotoAsync(url);
            await _contactPage.WaitForNetworkIdleAsync();
        }

        [Then(@"the contact information includes email and phone numbers")]
        [AllureStep("Verify contact information (email and phones)")]
        public async Task ThenContactInformationIncludesEmailAndPhoneNumbers()
        {
            var pageText = await _contactPage.GetPageTextAsync();
            _logger.Debug("Checking contact information presence");

            pageText.ShouldContain("franciskscarynacr@gmail.com");
            pageText.ShouldContain("+370 68 771365");
            pageText.ShouldContain("+375 29 5781488");

            _logger.Information("All contact information verified successfully");
        }
    }
}
