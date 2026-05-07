using Allure.Net.Commons.Attributes;
using Allure.ReqnrollPlugin;
using EhuTests.NUnit.Core;
using EhuTests.NUnit.Logging;
using EhuTests.NUnit.Pages;
using Microsoft.Playwright;
using Reqnroll;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Hooks
{
    [Binding]
    [AllureSuite("EHU Website Tests")]
    public class PlaywrightHooks
    {
        private readonly ScenarioContext _context;
        private static ILogger _logger => LoggerConfig.Logger;

        public PlaywrightHooks(ScenarioContext context) => _context = context;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            _logger.Information("=== Test Suite Started ===");
            _logger.Information($"Environment: OS={Environment.OSVersion}, .NET={Environment.Version}");
        }

        [BeforeScenario(Order = 0)]
        public async Task InitPlaywright()
        {
            _logger.Debug("Initializing Playwright singleton...");
            await PlaywrightSingleton.Instance.InitializeAsync();
            _logger.Debug("Playwright initialized successfully");
        }

        [BeforeScenario(Order = 1)]
        public async Task CreatePages()
        {
            _logger.Information($"Starting scenario: {_context.ScenarioInfo.Title}");
            var page = await PlaywrightSingleton.Instance.NewPageAsync();
            _context["page"] = page;
            _context["homePage"] = PageFactory.GetPage<HomePage>(page);
            _context["aboutPage"] = PageFactory.GetPage<AboutPage>(page);
            _context["contactPage"] = PageFactory.GetPage<ContactPage>(page);
            _context["searchResultsPage"] = PageFactory.GetPage<SearchResultsPage>(page);
            _logger.Debug("Page objects created successfully");
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            if (_context.TestError != null)
            {
                _logger.Error($"Scenario failed: {_context.ScenarioInfo.Title}");
                _logger.Error($"Error: {_context.TestError.Message}");
                _logger.Error($"StackTrace: {_context.TestError.StackTrace}");

                if (_context.TryGetValue("page", out IPage page))
                {
                    var screenshotPath = $"error_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
                    _logger.Error($"Screenshot saved: {screenshotPath}");
                }
            }
            else
            {
                _logger.Information($"Scenario passed: {_context.ScenarioInfo.Title}");
            }

            if (_context.TryGetValue("page", out IPage pageToClose))
            {
                await pageToClose.CloseAsync();
                _logger.Debug("Page closed");
            }
        }

        [AfterTestRun]
        public static async Task AfterTestRun()
        {
            await PlaywrightSingleton.Instance.CloseAsync();
            _logger.Information("=== Test Suite Finished ===");
            LoggerConfig.CloseAndFlush();
        }
    }
}
