using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NunitTesting
{
    internal class LifeCycle
    {
        [SetUp]//calls before running each test method

        public void T1()
        {
            //login(are u admin or not)
            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("Setup Method is called.");
            res.Dispose();
        }
        [TearDown]// calls after running each test method
        public void T2()
        {
            // do logging activity

            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("Teardown Method is called");
            res.Dispose();

        }
        [OneTimeSetUp]//calls before running test
        public void T3()
        {
            //database connection logic goes here

            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("OnTimeSetup Method is called");
            res.Dispose();
        }
        [OneTimeTearDown]// calls after all the test is executed
        public void T4()
        {
            // close the database connection

            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("Onetimeteardown Method is called");
            res.Dispose();

        }

    }
}
