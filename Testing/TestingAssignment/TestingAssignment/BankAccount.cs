using System;
using System.Collections.Generic;

namespace TestingAssignment
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }
        public List<string> History { get; } = new List<string>();

        public BankAccount(decimal openingBalance)
        {
            Balance = openingBalance;
        }

        // Exercise 2 + 5 + 7
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");

            Balance += amount;
            History.Add("Deposit " + amount);
        }

        // Exercise 3 + 8
        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds");

            Balance -= amount;
            History.Add("Withdraw " + amount);
        }

        // Exercise 9
        public void ApplyInterest(decimal rate)
        {
            Balance += Balance * rate;
        }
    }
}
