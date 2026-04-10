using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EhuTests.NUnit.Core
{
    public sealed class PlaywrightSingleton
    {
        private static readonly Lazy<PlaywrightSingleton> _instance =
           new Lazy<PlaywrightSingleton>(() => new PlaywrightSingleton());

        private IPlaywright _playwright;
        private IBrowser _browser;
        private bool _initialized;

        private PlaywrightSingleton() { }

        public static PlaywrightSingleton Instance => _instance.Value;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 100,
                Args = new[] { "--disable-blink-features=AutomationControlled" }
            });
            _initialized = true;
        }

        public async Task<IPage> NewPageAsync()
        {
            if (!_initialized)
                await InitializeAsync();

            var context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
                ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
                IgnoreHTTPSErrors = true
            });
            return await context.NewPageAsync();
        }

        public async Task CloseAsync()
        {
            if (_browser != null)
                await _browser.CloseAsync();
            _playwright?.Dispose();
            _initialized = false;
        }
    }
}
