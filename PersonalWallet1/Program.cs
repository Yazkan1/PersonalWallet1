using PersonalWallet1.Application;
using PersonalWallet1.ConsoleUI;
using PersonalWallet1.Infrastructure.SQL;

namespace PersonalWallet1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString =
               @"Server=localhost;Database=PersonalWalletDb;Trusted_Connection=True;TrustServerCertificate=True;";

            using var dbContext = new WalletDbContext(connectionString);

            IAccountRepository accountRepository = new SqlAccountRepository(dbContext);
            ITransactionRepository transactionRepository = new SqlTransactionRepository(dbContext);

            var service = new WalletService(accountRepository, transactionRepository);
            var ui = new WalletUi(service);

            ui.Run();
        }
    }
}