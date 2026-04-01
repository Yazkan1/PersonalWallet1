using PersonalWallet1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalWallet1.Application
{
    public interface IAccountRepository
    {
        IReadOnlyList<Account> GetAll();
        public Account GetById(int id);
        public void Save(Account account);
    }
}
