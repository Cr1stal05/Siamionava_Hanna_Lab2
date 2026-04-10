using EhuTests.NUnit.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Pages
{
    public class SearchResultsPage : BasePage
    {
        public async Task<bool> UrlContainsQueryAsync(string query)
        {
            string expected = $"/?s={query.Replace(" ", "+")}";
            await Page.WaitForURLAsync(url => url.Contains(expected), new() { Timeout = 10000 });
            return Page.Url.Contains(expected);
        }

        public async Task<bool> HasAnyLinkContainingTextAsync(string text)
        {
            var links = await Page.Locator("a").AllAsync();
            foreach (var link in links)
            {
                var linkText = await link.TextContentAsync();
                if (!string.IsNullOrEmpty(linkText) && linkText.Contains(text, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public async Task<bool> IsNoResultsMessagePresentAsync()
        {
            var body = await Page.TextContentAsync("body");
            return body.Contains("nothing found", StringComparison.OrdinalIgnoreCase) ||
                   body.Contains("no results", StringComparison.OrdinalIgnoreCase);
        }
    }
}
