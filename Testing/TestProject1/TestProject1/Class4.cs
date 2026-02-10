using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NunitTesting
{
    internal class Class4
    {
        [Test]
        public void Test1()
        {
            Helloclass ob = new Helloclass();
            int result = ob.AddNums(10, 20);
            Assert.That(result,Is.EqualTo(30));

        }
        [Test]
        public void Test2()
        {
            Helloclass ob = new Helloclass();
            int result = ob.Multiply(10, 20);
            Assert.That(result, Is.EqualTo(200));

        }
    }
}
