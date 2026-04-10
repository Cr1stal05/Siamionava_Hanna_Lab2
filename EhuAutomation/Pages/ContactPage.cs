using Patterns.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patterns.Pages
{
    public class ContactPage : BasePage
    {
        public async Task<string> GetPageTextAsync() => await Page.TextContentAsync("body");
    }
}
