using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task10
{
    internal class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; }
        public decimal Balance { get; set; }
        public BankAccount(int id, string owner, decimal balance)
        {
            Id = id;
            Owner = owner;
            Balance = balance;
        }
        public void Deposit(decimal amount)
        {
            if (amount<= 0)
            {
                throw new InvalidDepositException($"Couldn't be neggative");
            }
            if (amount >= 0)
            {
                Balance += amount;
                Console.WriteLine($"{Balance}AZN");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidWithdrawException($"Amount couldn't be neggative");
            }
            if (amount >Balance)
            { 
                throw new InsufficientFundsException($"insufficient balance");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"{Balance}AZN ");
            }
        }

              


        public void ShowBalance()
        {
            Console.WriteLine($" {Balance} AZN");
        }
    }

}

