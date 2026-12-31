#nullable enable
using AriaPrint.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class UserRepository
    {
        private readonly string _connectionString;
        private readonly ClassSQL db;

        // TODO: متدها با db ساده بشن

        public UserRepository(IConfiguration config, ClassSQL db)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
            this.db = db;
        }

        private SqlConnection Connection => new SqlConnection(_connectionString);

        public async Task<AppUser?> GetByPhoneNumberAsync(long phoneNumber)
        {
            using var conn = Connection;
            return await conn.QueryFirstOrDefaultAsync<AppUser>(
                "SELECT * FROM UsersTbl WHERE PhoneNumber = @PhoneNumber", new { PhoneNumber = phoneNumber });
        }

        public async Task<AppUser?> GetByIdAsync(int id)
        {
            using var conn = Connection;
            return await conn.QueryFirstOrDefaultAsync<AppUser>(
                "SELECT * FROM UsersTbl WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> CreateAsync(AppUser user)
        {
            using var conn = Connection;
            var sql = @"INSERT INTO UsersTbl (FirstName, LastName, PhoneNumber, PasswordHash, Role)
                    VALUES (@FirstName, @LastName, @PhoneNumber, @PasswordHash, @Role);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
            return await conn.ExecuteScalarAsync<int>(sql, user);
        }

        public async Task UpdatePasswordAsync(int id, string passwordHash)
        {
            using var conn = Connection;
            await conn.ExecuteAsync(
                "UPDATE UsersTbl SET PasswordHash = @passwordHash WHERE Id = @id",
                new { id, passwordHash });
        }
    }
}