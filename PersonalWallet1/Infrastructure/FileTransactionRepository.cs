using PersonalWallet1.Application;
using PersonalWallet1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Transaction = PersonalWallet1.Domain.Entities.Transaction;

namespace PersonalWallet1.Infrastructure
{
    public class FileTransactionRepository : ITransactionRepository
    {
        private readonly FileStorage storage;

        public FileTransactionRepository(FileStorage storage)
        {
            this.storage = storage;
        }

        public void Save(Transaction transaction)
        {
            var db = storage.Load();

            var newTransaction = new Transaction(db.NextId++, transaction.AccountId, transaction.Type, transaction.Amount, transaction.Date);
            db.Transactions.Add(newTransaction);

            storage.Save(db);

        }
        public IReadOnlyList<Transaction> GetByAccountId(int id)
        {
            var db = storage.Load();

            List<Transaction> transactions = new List<Transaction>();
            foreach (var t in db.Transactions)
            {
                if (t.Id == id)
                {
                    transactions.Add(t);
                }
            }
            return transactions;
        }
    }

}
