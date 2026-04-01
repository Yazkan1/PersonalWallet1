using PersonalWallet1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalWallet1.Infrastructure
{
    public class WalletStorage
    {
        public int NextId { get; set; } = 1;
        public List<Account> Accounts { get; set; } = new List<Account>();

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
