using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using Xunit;

namespace XUnit.Demo.Extensions
{
    public class ClientFixture : IAsyncLifetime
    {
        public SimpleClient Client { get; private set; }

        public Task InitializeAsync()
        {
            Client = new SimpleClient();
            Client.Open();      // ← לפני הטסט
            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            Client.Close();     // ← אחרי הטסט
            return Task.CompletedTask;
        }
    }
}
