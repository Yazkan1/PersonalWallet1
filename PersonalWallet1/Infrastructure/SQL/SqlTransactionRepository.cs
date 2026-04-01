using Microsoft.Data.SqlClient;
using PersonalWallet.Infrastructure.SQL;
using PersonalWallet1.Application;
using PersonalWallet1.Domain.Entities;
using PersonalWallet1.Domain.Enums;
using PersonalWallet1.Domain.ValueObjects;

namespace PersonalWallet1.Infrastructure.SQL
{
    public class SqlTransactionRepository : ITransactionRepository
    {
        private readonly WalletDbContext context;

        public SqlTransactionRepository(WalletDbContext context)
        {
            this.context = context;
        }

        public void Save(Transaction transaction)
        {
            using var cmd = new SqlCommand(
                @"INSERT INTO Transactions (AccountId, Type, Amount, [Date])
                  VALUES (@accountId, @type, @amount, @date)",
                context.Connection);

            cmd.Parameters.AddWithValue("@accountId", transaction.AccountId);
            cmd.Parameters.AddWithValue("@type", (int)transaction.Type);
            cmd.Parameters.AddWithValue("@amount", transaction.Amount.Amount);
            cmd.Parameters.AddWithValue("@date", transaction.Date);

            cmd.ExecuteNonQuery();
        }

        public IReadOnlyList<Transaction> GetByAccountId(int id)
        {
            using var cmd = new SqlCommand(
                @"SELECT Id, AccountId, Type, Amount, [Date]
                  FROM Transactions
                  WHERE AccountId = @id
                  ORDER BY [Date] DESC",
                context.Connection);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            List<Transaction> transactions = new();

            while (reader.Read())
            {
                transactions.Add(new Transaction(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    (TransactionType)reader.GetInt32(2),
                    new Money(reader.GetDecimal(3)),
                    reader.GetDateTime(4)));
            }

            return transactions;
        }
    }
}