using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersonalWallet1.Domain.Entities;

namespace PersonalWallet1.Application
{
    public interface ITransactionRepository
    {
        public void Save(Transaction transaction);
        public IReadOnlyList<Transaction> GetByAccountId(int id);
        // IReadOnlyList<Transaction> GetByAccountId();
    }
}
