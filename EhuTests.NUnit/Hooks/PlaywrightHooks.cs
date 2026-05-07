using EhuTests.NUnit.Core;
using EhuTests.NUnit.Pages;
using Microsoft.Playwright;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Hooks
{
    [Binding]
    public class PlaywrightHooks
    {
        private readonly ScenarioContext _context;

        public PlaywrightHooks(ScenarioContext context) => _context = context;

        [BeforeScenario(Order = 0)]
        public async Task InitPlaywright() => await PlaywrightSingleton.Instance.InitializeAsync();

        [BeforeScenario(Order = 1)]
        public async Task CreatePages()
        {
            var page = await PlaywrightSingleton.Instance.NewPageAsync();
            _context["page"] = page;
            _context["homePage"] = PageFactory.GetPage<HomePage>(page);
            _context["aboutPage"] = PageFactory.GetPage<AboutPage>(page);
            _context["contactPage"] = PageFactory.GetPage<ContactPage>(page);
            _context["searchResultsPage"] = PageFactory.GetPage<SearchResultsPage>(page);
        }

        [AfterScenario]
        public async Task ClosePage()
        {
            if (_context.TryGetValue("page", out IPage page))
                await page.CloseAsync();
        }

        [AfterScenario]
        public async Task LogFailure()
        {
            if (_context.TestError != null)
            {
                Console.WriteLine($"Test failed: {_context.TestError.Message}");
                if (_context.TryGetValue("page", out IPage page))
                {
                    await page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = $"error_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                    });
                    Console.WriteLine($"Screenshot saved: error_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                }
            }
        }

        [AfterTestRun]
        public static async Task ClosePlaywright() => await PlaywrightSingleton.Instance.CloseAsync();
    }
}
