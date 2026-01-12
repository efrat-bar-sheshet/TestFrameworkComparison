using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUnit.Demo.DriverInjection
{
    using Xunit.Sdk;
    using System.Collections.Generic;
    using System.Reflection;

    namespace XUnitDriverDemo
    {
        public class DriverDataAttribute : DataAttribute
        {
            public override IEnumerable<object[]> GetData(MethodInfo testMethod)
            {
                // יוצר Driver חדש לכל טסט ומחזיר אותו בתוך מערך אובייקטים
                yield return new object[] { new DisposableDriver() };
            }
        }
    }

}
