using PersonalWallet1.Application;
using PersonalWallet1.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace PersonalWallet1.ConsoleUI
{
    public class WalletUi
    {
        private readonly WalletService walletService;
        public WalletUi(WalletService walletService)
        {
            this.walletService = walletService;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("====== Wallet System=====");
                Console.WriteLine("1 Create account");
                Console.WriteLine("2 Add income");
                Console.WriteLine("3 Add expense");
                Console.WriteLine("4 Show account");
                Console.WriteLine("5 Show transaction");
                Console.WriteLine("0 Exit");

                Console.Write("Choose : ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        CreateAccount();
                        break;

                    case "2":
                        CreateTransaction(TransactionType.Income);
                        break;

                    case "3":
                        CreateTransaction(TransactionType.Expense);
                        break;
                    case "4":
                        ShowAccounts();
                        break;
                    case "5":
                        ShowTransaction();
                        break;
                    case "0":
                        running = false;
                        break;


                }
            }
        }

        private void ShowTransaction()
        {
            try
            {
                Console.Write("Enter Account Id (leave empty for all): ");
                string input = Console.ReadLine();
                var transactions = walletService.GetTransactions(int.Parse(input));


                if (transactions.Count == 0)
                {
                    Console.WriteLine("No transactions found");
                }

                foreach (var t in transactions)
                {
                    Console.WriteLine($"{t.Id} | {t.AccountId} | {t.Type} | {t.Amount} | {t.Date} ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }


        private void ShowAccounts()
        {
            var account = walletService.GetAccounts();
            try
            {
                if (account.Count == 0)
                {
                    Console.WriteLine("No accounts found");
                }
                foreach (var acc in account)
                {
                    Console.WriteLine($"{acc.Id} | {acc.Name} | {acc.Type} | {acc.Balance.Amount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }

        private void CreateTransaction(TransactionType type)
        {
            Console.Write("Account id: ");
            int accountId = int.Parse(Console.ReadLine());

            Console.WriteLine("Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            //Console.Write("Type: ");
            //TransactionType type = TransactionType.Income;

            walletService.AddTransaction(accountId, amount, type);

            Console.WriteLine("Transaction added!");
            Console.ReadKey();
        }


        private void CreateAccount()
        {
            Console.Write("Name");
            string name = Console.ReadLine();

            Console.WriteLine("Type: ");
            Console.WriteLine("Cash: 0");
            Console.WriteLine("Bank: 1");
            Console.WriteLine("DebitCard: 2");
            Console.WriteLine("VirtualCard: 3");
            Console.WriteLine("SavingBank: 4");

            Console.Write("Chose type: ");
            int type = int.Parse(Console.ReadLine());

            var typeAccount = (AccountType)type;
            Console.Write("Initial amount: ");

            decimal amount = decimal.Parse(Console.ReadLine());
            try
            {
                walletService.CreateAccount(name, typeAccount, amount);
                Console.WriteLine("New account created!");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
