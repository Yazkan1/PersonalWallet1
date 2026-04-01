using PersonalWallet1.Domain.Entities;
using PersonalWallet1.Domain.Enums;
using PersonalWallet1.Domain.ValueObjects;
using MyTransation = PersonalWallet1.Domain.Entities.Transaction;
namespace PersonalWallet1.Application
{
    public class WalletService
    {
        private readonly IAccountRepository accountRepository;
        private readonly ITransactionRepository transactionRepository;

        public WalletService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            this.accountRepository = accountRepository;
            this.transactionRepository = transactionRepository;
        }
        public void CreateAccount(string name, AccountType type, decimal balance)
        {
            var account = new Account(0, name, type, new Money(balance));
            accountRepository.Save(account);
        }
        public void AddTransaction(int accountId, decimal amount, TransactionType type)
        {
            var account = accountRepository.GetById(accountId);
            var money = new Money(amount);

            if (type == TransactionType.Income)
            {
                account.Deposit(money);
            }
            else
            {
                account.Withdraw(money);
            }

            accountRepository.Save(account);

            var transaction = new MyTransation(0, accountId, type, money, DateTime.Now);
            transactionRepository.Save(transaction);
        }
        public IReadOnlyList<Account> GetAccounts()
        {
            return accountRepository.GetAll();
        }
        public IReadOnlyList<MyTransation> GetTransactions(int id)
        {
            return transactionRepository.GetByAccountId(id);
        }
    }
}
