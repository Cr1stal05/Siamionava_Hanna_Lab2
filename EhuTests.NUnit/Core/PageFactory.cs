using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhuTests.NUnit.Core
{
    public static class PageFactory
    {
        public static T GetPage<T>(IPage page) where T : BasePage, new()
        {
            var instance = new T();
            instance.SetPage(page);
            return instance;
        }
    }
}
