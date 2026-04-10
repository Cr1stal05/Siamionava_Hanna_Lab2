using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Core
{
    public abstract class BasePage
    {
        protected IPage Page { get; private set; }

        public void SetPage(IPage page)
        {
            Page = page;
        }

        public async Task GotoAsync(string url)
        {
            await Page.GotoAsync(url);
        }

        public async Task<string> GetUrlAsync() => Page.Url;

        public async Task WaitForNetworkIdleAsync() => await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
