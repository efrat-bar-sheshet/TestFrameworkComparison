using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.Extensions
{
    public class SimpleClient
    {
        public void Open()
        {
            Console.WriteLine("Client opened");
        }

        public void Close()
        {
            Console.WriteLine("Client closed");
        }

        public string Fetch()
        {
            return "ok";
        }
    }

}
