using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingAssignment
{
    public  class SetupAndTearDown
    {
        [SetUp]
        public void SetUp()
        {
            Console.WriteLine("[SetUp] runs before each test.");
        }
        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("[TearDown] after each test.");
        }
     //   [Test]
        public void Test1()
        {
            Console.WriteLine("Test1 is Executed");
            Assert.Pass();
        }

     //   [Test]
        public void Test2()
        {
            Console.WriteLine("Test2 is Executed.");
            Assert.Pass();
        }

    }
}
