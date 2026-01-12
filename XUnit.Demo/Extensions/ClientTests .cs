using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace XUnit.Demo.Extensions
{

    public class ClientTests : IClassFixture<ClientFixture>
    {
        private readonly SimpleClient _client;

        public ClientTests(ClientFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public void Fetch_Data()
        {
            var result = _client.Fetch();
            Assert.Equal("ok", result);
        }
    }

}
