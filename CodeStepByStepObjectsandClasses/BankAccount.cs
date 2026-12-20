using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepObjectsandClasses
{
    internal class BankAccountMain
    {
        public static void Main()
        {
            BankAccount ba = new BankAccount("Miranda");
            int amount = -100;
            ba.Deposit(amount);

            BankAccount jimAcc = new BankAccount("Jimmy");
            jimAcc.Deposit(10);
            jimAcc.Deposit(50);
            jimAcc.Deposit(10);
            jimAcc.Deposit(70);
            jimAcc.TransactionFee(5);

            BankAccount benAcc = new BankAccount("Ben");
            benAcc.Deposit(90);
            BankAccount aliceAcc = new BankAccount("Alice");
            aliceAcc.Deposit(25);
            benAcc.Transfer(aliceAcc, 5);
            Console.WriteLine(benAcc.ToString());
            Console.WriteLine(aliceAcc.ToString());

            // two transactions
            benAcc.Transfer(aliceAcc, 5);
            Console.WriteLine(benAcc.ToString());
            Console.WriteLine(aliceAcc.ToString());

        }
    }

    internal class BankAccount
    {
        private string name;
        private double balance;
        private int transAmount;

        // Default constructor, creates a new account for the user with a balance of 0
        public BankAccount(string n)
        {
            this.name = n;
            balance = 0;
        }

        // Read-only account name as a string
        public string Name
        {
            get { return name; }
        }

        // Read-only account balance as a double
        public double Balance
        {
            get { return balance; }
        }

        // Deposits the set amount of money into the user's account
        public void Deposit(double amount)
        {
            // Add to balance if amount is positive.
            if (amount >= 0)
            {
                balance += amount;
                transAmount++;
            }
            // If negative do nothing.
        }

        // Withdraws a set amount of money from the user's account unless it's over the amount they have available.
        public void Withdraw(double amount)
        {
            // Check validity of input, should not be negatives
            if(amount < 0)
            {
                return;
            }
            // if the amount is equal to or less than the balance withdraw
            if (amount <= balance)
            {
                balance -= amount;
                transAmount++;
            }

            
            // Otherwise, do nothing.
        }

        public bool TransactionFee(double amount)
        {
            double totalFee = 0.0;

            for (int i = 1; i <= transAmount; i++)
            {
                totalFee += amount * i;
            }

            if (balance - totalFee > 0.0)
            {
                balance -= totalFee;
                return true;
            }
            else
            {
                balance = 0.0;
                return false;
            }
        }

        public void Transfer(BankAccount destination, double amount)
        {
            double transferFee = 5;
            double total = transferFee + amount;
            if (balance >= total)
            {
                balance -= total;
                destination.balance += amount;
                transAmount++;
                destination.transAmount++;
                return;
            }
            else if (balance < amount || balance > 5.00)
            {
                amount = balance - transferFee;
                destination.balance += amount;
                balance = 0;
                transAmount++;
                return;
            }
            return;
        }
        public override string ToString() 
        {
            // Place negative sign before the dollar sign
            if(balance < 0)
            {
                return name + ", -$" + ((-1) * balance).ToString("F2");
            }

            return name + ", $" + balance.ToString("F2");
        }
    }

}
