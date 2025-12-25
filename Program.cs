using static task4.Account;

namespace task4
{
    public class Account
    {
        public string Name { get; set; }
        public double Balance { get; set; }

        public Account(string name, double balance)
        {
            Name = name;
            Balance = balance;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public  bool Withdraw(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public class SavingsAccount : Account
        {
            public double InterestRate { get; set; }

            public SavingsAccount(string name, double balance, double interestRate)
                : base(name, balance)
            {
                InterestRate = interestRate;
            }

            public  void Deposit(double amount)
            {
                double interest = amount * InterestRate / 100;
                Balance += amount + interest;
            }
        }


    }
    public class CheckingAccount : Account
    {
        private const double Fee = 1.50;

        public CheckingAccount(string name, double balance)
            : base(name, balance)
        {
        }

        public  bool Withdraw(double amount)
        {
            double total = amount + Fee;
            if (Balance >= total)
            {
                Balance -= total;
                return true;
            }
            return false;
        }
    }
    public class TrustAccount : SavingsAccount
    {
        private int withdrawalCount = 0;

        public TrustAccount(string name, double balance, double interestRate)
            : base(name, balance, interestRate)
        {
        }

        public  void Deposit(double amount)
        {
            base.Deposit(amount);

            if (amount >= 5000)
            {
                Balance += 50; 
            }
        }


        public  bool Withdraw(double amount)
        {
            if (withdrawalCount >= 3)
                return false;

            if (amount > Balance * 0.20)
                return false;

            bool success = base.Withdraw(amount);
            if (success)
                withdrawalCount++;

            return success;
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            TrustAccount t = new TrustAccount("Akrab", 10000, 5);

            t.Deposit(6000);   
            t.Withdraw(1000);
            t.Withdraw(1000);
            t.Withdraw(1000);

            Console.WriteLine(t.Balance);

        }
    }
}
