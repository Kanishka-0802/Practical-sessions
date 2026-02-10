namespace NunitTesting

{
    public class Tests

    {

        [Test]
        public void Add()
        {
            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("Add Method is called");
            res.Dispose();
            Assert.Pass();
        }
        [Test]
        public void Divide()
        {
            var res = File.AppendText("C:\\Users\\kanishkac\\Desktop\\Testing\\app.text");
            res.WriteLine("divide Method is called");
            res.Dispose();
            Assert.Pass();
        }

        [Test]
        public void Test1()
        {
            //this method is created for test Add method
            // you have to create a method for testing if it is fifty methods in Addition.cs code you have test for fifty methods in Program.cs


            //step-1 Arrange
            // Keeping objects and required parameter ready , what ever its required to test Add keep
            Addition obj = new Addition();
            int a = 8;
            int b = 3;

            //step-2 Act

            //Executes add methods retrive the result
            int result = obj.Add(a, b);

            //step-3 Assert
            // whether program will return same output or not
            //compulsory you need to give the expectations

            Assert.That(result, Is.EqualTo(11));
            //  Assert.AreEqual(a, result);  compling but shows warming
        }
        [Test]
        [TestCase(10, 5, 5)]//parameterized test
        [TestCase(-3, 2, -5)]
        [TestCase(-3, -5, 2)]
        //[TestCaseSource(nameof(Mycombination))]
        // [TestCaseSource(nameof(GetDataFromCsv))]
        public void Test2(int a, int b, int c)
        {
            //this method is created for test sub method
            Addition sub = new Addition();
            //int a = 8;
            //int b = 3;
            int result = sub.Sub(a, b);
            Assert.That(result, Is.EqualTo(c));

        }
        private static object[] Mycombination =
        {
            new object[]{2,3,5},
            new object[]{-1,5,4},
            new object[]{0,0,0}
        };
        //static IEnumerable<object[]> GetDataFromCsv()
        //{
        //    foreach (var line in File.ReadAllLines("C:\\Users\\kanishkac\\Desktop\\ExcelFiles\\data.csv")) 
        //    {
        //        var parts = line.Split(',');
        //        yield return new object[]
        //        {
        //            int.Parse(parts[0]),
        //            int.Parse(parts[1]),
        //            int.Parse(parts[2]),
        //        };
        //    }
        //}
        // it is working but system don't have access for excel 





    }
}