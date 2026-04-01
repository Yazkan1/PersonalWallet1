using PersonalWallet1.Domain.Enums;
using PersonalWallet1.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalWallet1.Domain.Entities
{
    public class Transaction
    {
        private int amount;
        private decimal amount1;

        public int Id { get; private set; }

        public int AccountId { get; set; }

        public TransactionType Type { get; private set; }
        public Money Amount { get; private set; }

        public DateTime Date { get; set; }
        public Money Money { get; }
        public DateTime Now { get; }

        //public Transaction() { }

        public Transaction(int id, int accountId, TransactionType type, Money amount, DateTime date)
        {
            if (id < 0) throw new ArgumentException("Result must be positive");
            if (AccountId < 0) throw new ArgumentException("Result must be positive");
            Id = id;
            AccountId = accountId;
            Type = type;
            Amount = amount;
            Date = date;
        }

      

        //public Transaction(int accountId, TransactionType type, Money money, DateTime now)
        //{
        //    AccountId = accountId;
        //    Type = type;
        //    Money = money;
        //    Now = now;
        //}

        //public Transaction(int accountId, int amount, TransactionType type)
        //{
        //    AccountId = accountId;
        //    this.amount = amount;
        //    Type = type;
        //}

        //public Transaction(int accountId, decimal amount1, TransactionType type)
        //{
        //    AccountId = accountId;
        //    this.amount1 = amount1;
        //    Type = type;
        //}
    }
}
