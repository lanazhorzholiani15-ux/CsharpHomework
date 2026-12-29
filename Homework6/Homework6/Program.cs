using System.Runtime;
using System.Security.Cryptography.X509Certificates;

namespace Homework6
{
    public class account {
        private string accountID;
        private string currency;
        private double balance;

        //constructor
        public account(string accountID, string currency, double balance)
        {
            AccountID = accountID;
            Currency = currency;
            Balance = balance;
        }
        //property
        public double Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                {
                    balance = value;
                }
                else
                {
                    throw new ArgumentException("balance must be positive!");
                }
            }
        }

        public string AccountID
        {
            get { return accountID; }
            set
            {
                if (value.Length == 22)
                {
                    accountID = value;
                }
                else
                {
                    throw new ArgumentException("account number must contain 22 numbre!");
                }
            }
        }

        public string Currency
        {
            get { return currency; }
            set
            {
                if (value.Length == 3)
                {
                    currency = value;
                }
                else
                {
                    throw new ArgumentException("currency code must contain 3 symbols!");
                }
            }
        }

        //deposit withdraw and transfer functions 

        public void Deposit(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("amount must be positive number!");
            }
            else
            {
                Balance += amount;
            }
        }

        public void Withdraw(double amount)
        {
            if (amount < 0 || amount > Balance)
            {
                throw new ArgumentException("cant withdraw with that amount!");
            }
            else
            {
                Balance -= amount;
            }
        }

        public void TransferTo(account target, double amount)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (amount <= 0)
            {
                throw new ArgumentException("amount must be positive number!");
            }

            if (Currency != target.Currency)
            {
                throw new ArgumentException("target currency is different!");
            }

            if (Balance < amount)
            {
                throw new ArgumentException("do not have enough amount to transfer!");
            }

            Balance -= amount;
            target.Balance += amount;
        }


    }

    public class Client
    {
        public string Name { get; set; }
        public string Lastname { get; set; }
        private string id;
        public account acc { get; set; }

        public Client(string name, string lastname, string id, account acc) {
            ID = id;
            Name = name;
            Lastname = lastname;
            this.acc = acc;
        }
        public string ID
        {
            get { return id; }
            set
            {
                if (value.Length == 11)
                {
                    id = value;
                }
                else
                {
                    throw new ArgumentException("id must contain 11 numbers");
                }
            }
        }



    }




    internal class Program
    {

        static void Main(string[] args)
        {
            try
            {
                account acc1 = new account("1234567890123456789012", "GEL", 500);
                account acc2 = new account("9876543210987654321098", "GEL", 200);


                Client c1 = new Client("Lana", "Zhorzholiani", "01012012345", acc1);
                Client c2 = new Client("Nika", "Zhorzholiani", "01012054321", acc2);

                Console.WriteLine("-------------INFO-----------");
                Console.WriteLine($"{c1.Name} {c1.Lastname} ({c1.ID}): {c1.acc.Balance} {c1.acc.Currency}");
                Console.WriteLine($"{c2.Name} {c2.Lastname} ({c2.ID}): {c2.acc.Balance} {c2.acc.Currency}");


                c1.acc.Deposit(150);
                Console.WriteLine("------DEPOSIT-------");
                Console.WriteLine($"{c1.Name}---{c1.acc.Balance} ;{c1.acc.Currency}");

                Console.WriteLine("------WITHDRAW-------");
                c2.acc.Withdraw(50);
                Console.WriteLine($"{c2.Name}-- {c2.acc.Balance} {c2.acc.Currency}");

                Console.WriteLine("------TRANSFER TO -------");
                c1.acc.TransferTo(c2.acc, 300);
                Console.WriteLine($" {c1.Name} -> {c2.Name} -- 300 GEL");
                Console.WriteLine($"{c1.Name}: {c1.acc.Balance} {c1.acc.Currency}");
                Console.WriteLine($"{c2.Name}: {c2.acc.Balance} {c2.acc.Currency}");


                c2.acc.TransferTo(c1.acc, 10000);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }
            Console.ReadKey();
        }
    }

}
