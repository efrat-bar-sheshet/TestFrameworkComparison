using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework.Interfaces;
using System;

namespace NUnit.Demo.Extensions
{


    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class LogExtensionAttribute : Attribute, ITestAction , 
    {
        public void BeforeTest(ITest test)
        {
            Console.WriteLine($"[BeforeTest] {test.Name}");
        }

        public void AfterTest(ITest test)
        {
            Console.WriteLine($"[AfterTest] {test.Name}");
        }
        //אומר לNUNIT שההרחבה חלה על הטסטים
        public ActionTargets Targets => ActionTargets.Test;

    }

}
