using Patterns.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EhuTests.XUnit
{
    public class PlaywrightFixture : IAsyncLifetime
    {
        public async Task InitializeAsync() => await PlaywrightSingleton.Instance.InitializeAsync();
        public async Task DisposeAsync() => await PlaywrightSingleton.Instance.CloseAsync();
    }

    [CollectionDefinition("Playwright collection")]
    public class PlaywrightCollection : ICollectionFixture<PlaywrightFixture> { }
}
