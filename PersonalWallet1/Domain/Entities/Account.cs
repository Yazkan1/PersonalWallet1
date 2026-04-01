using PersonalWallet1.Domain.Enums;
using PersonalWallet1.Domain.ValueObjects ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalWallet1.Domain.Entities
{
    public class Account
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public AccountType Type { get; private set; }

        public Money Balance { get; private set; }

       // public Account() { }

        public Account(int id, string name, AccountType type, Money balance)
        {
            if (id < 0) throw new ArgumentException("Result must be positive");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Account name is required");
            Id = id;
            Name = name;
            Type = type;
            Balance = balance;
        }
        //deposit 
        //    withdraw
        public void Deposit(Money amount)
        {
            if (amount.Amount <= 0) throw new ArgumentException("Amount must be positive");
            Balance = Balance.Add(amount);
        }
        public void Withdraw(Money amount)
        {
            if (amount.Amount <= 0) throw new ArgumentException("Amount must be positive");
            Balance = Balance.Substract(amount);
        }
    }
}
