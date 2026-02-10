namespace TestingAssignment
{
    public class Tests
    {

        //--------------------------- Exercise 1-----------------------

        //  [Test]

        //  public void Test1()
        //  {
        //      Calculator calculator = new Calculator();
        //      int result = calculator.Square(2);
        //      Assert.That(result, Is.EqualTo(4));
        //  }
        // // --------------------------- Exercise 2------------------------

        //  [Test]
        //  public void Test2()
        //  {
        //      StringHelper helper = new StringHelper();
        //      string input = "hello";
        //      string result = helper.ToUpper(input);
        //      Assert.That(result.Length, Is.EqualTo(5));
        //      Assert.That(result.StartsWith('H'), Is.EqualTo(true));
        //      Assert.That(result, Is.EqualTo("HELLO"));

        //  }
        // // --------------------------- Exercise 3------------------------
        //  [Test]
        //  [TestCase(2, 3, 6)]
        //  [TestCase(-1, 5, -5)]
        //  [TestCase(0, 19, 0)]
        //  public void Test3(int a, int b, int c)
        //  {

        //      MultipleParameter multi = new MultipleParameter();


        //      int result = multi.Multiply(a, b);
        //      Assert.That(result, Is.EqualTo(c));
        //  }

        ////  --------------------------- Exercise 4------------------------

        //  [Test]
        //  public void Test4()
        //  {
        //      StudentService student = new StudentService();
        //      Assert.Throws<ArgumentException>(() => student.ValidateAge(-10));

        //      //  Assert.Throws<ArgumentException>(() => student.ValidateAge(10));
        //  }

        // // -------------------------- Part 2: Intermediate Level(Collections, Mocking, Constraints)----------------------

        // // ------------------------------Exercise 6----------------------------------

        //  [Test]
        //  public void Test6()
        //  {
        //      Collections collect = new Collections();
        //      var result = collect.GetEvenNumbers();
        //      Assert.That(result.Count, Is.EqualTo(4));
        //      Assert.That(result, Is.Ordered);

        //      CollectionAssert.AreEqual(new List<int> { 2, 4, 6, 8 }, result);
        //      // or  Assert.That(result.All(n => n % 2 == 0), Is.True);


        //  }

        ////  ------------------------------Exercise 7----------------------------------


        //  [Test]

        //  public void Test7()
        //  {
        //      StringConstraints constraint = new StringConstraints();
        //      string input = "kanishka";

        //      Assert.That(input.StartsWith('k'), Is.EqualTo(true));
        //      Assert.That(input.EndsWith('a'), Is.EqualTo(true));
        //      Assert.That(input.Contains("h"), Is.EqualTo(true));
        //      Assert.That(input.Length, Is.EqualTo(8));
        //  }

        //  //------------------------------Exercise 8-----------------------

        //  [Test]
        //  public async Task Test8()
        //  {

        //      AsynchronousMethod asynchronous = new AsynchronousMethod();
        //      int result = await asynchronous.GetMarksAsync(); 
        //      Assert.That(result, Is.EqualTo(90));
        //  }

        //--------------------------Exercise 9--------------------------------

        //[TestCaseSource(typeof(StudentMark),nameof(StudentMark.Marks)) ]
        //public void Test9(int mark)
        //{
        //    Assert.That(mark, Is.GreaterThan(40));
        //}

        //--------------------------part3-Exercise 1---------------------

       
        [Test]
        public void Test10()
        {
            var account = new BankAccount(500);
            Assert.That(account.Balance, Is.EqualTo(500));
        }

        [Test]
        public void Test11()
        {
            var account = new BankAccount(1000);
            account.Deposit(200);
            Assert.That(account.Balance, Is.EqualTo(1200));
        }

        [Test]
        public void Test12()
        {
            var account = new BankAccount(500);
            account.Withdraw(300);
            Assert.That(account.Balance, Is.EqualTo(200));
        }

        [Test]
        public void Test13()
        {
            var account = new BankAccount(500);
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(600));
        }

        [TestCase(100, 50, 150)]
        [TestCase(0, 100, 100)]
        //[TestCase(500, 0, 500)]
        public void Test14(decimal opening, decimal deposit, decimal expected)
        {
            var account = new BankAccount(opening);
            account.Deposit(deposit);
            Assert.That(account.Balance, Is.EqualTo(expected));
        }

        [Test]
        public void Test15()
        {
            var account = new BankAccount(0);
            account.Deposit(100);
            account.Deposit(200);
            Assert.That(account.History.Count, Is.EqualTo(2));
        }

        
        public static IEnumerable<object[]> WithdrawalCases()
        {
            yield return new object[] { 1000m, 200m, 800m };
            yield return new object[] { 500m, 100m, 400m };
            yield return new object[] { 250m, 50m, 200m };
        }

        [TestCaseSource(nameof(WithdrawalCases))]
        public void Test16(decimal opening, decimal withdraw, decimal expected)
        {
            var account = new BankAccount(opening);
            account.Withdraw(withdraw);
            Assert.That(account.Balance, Is.EqualTo(expected));
        }

        [Test]
        public void Test17()
        {
            var account = new BankAccount(500);
            var ex = Assert.Throws<ArgumentException>(() => account.Deposit(-100));
            StringAssert.Contains("positive", ex.Message);
        }

        [Test]
        public void Test18()
        {
            var account = new BankAccount(500);
            try
            {
                account.Withdraw(600);
            }
            catch (InvalidOperationException)
            {
                
            }
            Assert.That(account.Balance, Is.EqualTo(500));
        }

        [Test]
        public void Test19()
        {
            var account = new BankAccount(1000);
            account.ApplyInterest(0.05m);
            Assert.That(account.Balance, Is.EqualTo(1050));
        }

    }
}