using PersonalWallet1.Application;
using PersonalWallet1.ConsoleUI;
using PersonalWallet1.Infrastructure;
using System.Security.AccessControl;

namespace PersonalWallet1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var storage = new FileStorage("wallet.json");

            IAccountRepository accountRepository = new FileAccountRepository(storage);

            ITransactionRepository transactionRepository = new FileTransactionRepository(storage);

            var service = new WalletService(accountRepository, transactionRepository);

            var ui = new WalletUi(service);

            ui.Run();
        }
    }
}
