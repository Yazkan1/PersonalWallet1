using Microsoft.Data.SqlClient;
using PersonalWallet.Infrastructure.SQL;
using PersonalWallet1.Application;
using PersonalWallet1.Domain.Entities;
using PersonalWallet1.Domain.Enums;
using PersonalWallet1.Domain.ValueObjects;

namespace PersonalWallet1.Infrastructure.SQL
{
    public class SqlAccountRepository : IAccountRepository
    {
        private readonly WalletDbContext context;

        public SqlAccountRepository(WalletDbContext context)
        {
            this.context = context;
        }

        public Account GetById(int id)
        {
            using var cmd = new SqlCommand(
                "SELECT Id, Name, Type, Balance FROM Accounts WHERE Id = @id",
                context.Connection);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                throw new Exception("Account not found");

            return new Account(
                reader.GetInt32(0),
                reader.GetString(1),
                (AccountType)reader.GetInt32(2),
                new Money(reader.GetDecimal(3)));
        }

        public IReadOnlyList<Account> GetAll()
        {
            using var cmd = new SqlCommand(
                "SELECT Id, Name, Type, Balance FROM Accounts",
                context.Connection);

            using var reader = cmd.ExecuteReader();

            List<Account> accounts = new();

            while (reader.Read())
            {
                accounts.Add(new Account(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    (AccountType)reader.GetInt32(2),
                    new Money(reader.GetDecimal(3))));
            }

            return accounts;
        }

        public void Save(Account account)
        {
            if (account.Id == 0)
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Accounts (Name, Type, Balance)
                      VALUES (@name, @type, @balance)",
                    context.Connection);

                cmd.Parameters.AddWithValue("@name", account.Name);
                cmd.Parameters.AddWithValue("@type", (int)account.Type);
                cmd.Parameters.AddWithValue("@balance", account.Balance.Amount);

                cmd.ExecuteNonQuery();
            }
            else
            {
                using var cmd = new SqlCommand(
                    @"UPDATE Accounts
                      SET Name = @name,
                          Type = @type,
                          Balance = @balance
                      WHERE Id = @id",
                    context.Connection);

                cmd.Parameters.AddWithValue("@id", account.Id);
                cmd.Parameters.AddWithValue("@name", account.Name);
                cmd.Parameters.AddWithValue("@type", (int)account.Type);
                cmd.Parameters.AddWithValue("@balance", account.Balance.Amount);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
