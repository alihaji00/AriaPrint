using AriaPrint.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class UserSessionRepository
    {
        private readonly string _connectionString;

        public UserSessionRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection Connection => new SqlConnection(_connectionString);

        // ایجاد نشست جدید
        public async Task CreateAsync(UserSession session)
        {
            using var conn = Connection;

            const string sql = @"
                INSERT INTO UserSessionsTbl
                (
                    Id,
                    UserId,
                    CreatedAt,
                    LastActivityAt,
                    ExpiresAt,
                    IpAddress,
                    UserAgent
                )
                VALUES
                (
                    @Id,
                    @UserId,
                    @CreatedAt,
                    @LastActivityAt,
                    @ExpiresAt,
                    @IpAddress,
                    @UserAgent
                )";
            await conn.ExecuteAsync(sql, session);
        }

        // دریافت نشست های معتبر یک کاربر
        public async Task<IEnumerable<UserSession>> GetActiveSessionsAsync(int userId)
        {
            using var conn = Connection;

            const string sql = @"
                SELECT *
                FROM UserSessionsTbl
                WHERE UserId = @UserId
                  AND RevokedAt IS NULL
                  AND ExpiresAt > SYSUTCDATETIME()
                ORDER BY LastActivityAt DESC";

            return await conn.QueryAsync<UserSession>(
                sql, new { UserId = userId });
        }

        // بررسی اعتبار یک نشست
        public async Task<bool> IsSessionValidAsync(Guid sessionId, int userId)
        {
            using var conn = Connection;

            const string sql = @"
                SELECT COUNT(1)
                FROM UserSessionsTbl
                WHERE Id = @SessionId
                  AND UserId = @UserId
                  AND RevokedAt IS NULL
                  AND ExpiresAt > SYSUTCDATETIME()";

            return await conn.ExecuteScalarAsync<int>(
                sql,
                new { SessionId = sessionId, UserId = userId }
            ) > 0;
        }

        // به روز رسانی آخرین فعالیت
        public async Task UpdateLastActivityAsync(Guid sessionId)
        {
            using var conn = Connection;

            const string sql = @"
                UPDATE UserSessionsTbl
                SET LastActivityAt = SYSUTCDATETIME()
                WHERE Id = @SessionId
                  AND RevokedAt IS NULL";
            await conn.ExecuteScalarAsync(sql, new { SessionId = sessionId });
        }

        //ابطال تمام نشست های دیگر کاربر
        public async Task RevokeOtherSessionsAsync(int userId, Guid currentSessionId)
        {
            using var conn = Connection;

            const string sql = @"
                UPDATE UserSessionsTbl
                SET RevokedAt = SYSUTCDATETIME()
                WHERE UserId = @UserId
                  AND Id <> @CurrentSessionId
                  AND RevokedAt IS NULL";

            await conn.ExecuteScalarAsync(
                sql,
                new
                {
                    UserId = userId,
                    CurrentSessionId = currentSessionId
                }
            );
        }

        // ابطال یک نشست مشخص با آیدی
        public async Task RevokeSessionByIdAsync(Guid sessionId, int userId)
        {
            using var conn = Connection;

            const string sql = @"
                UPDATE UserSessionsTbl
                SET RevokedAt = SYSUTCDATETIME()
                WHERE Id = @SessionId
                  AND UserId = @UserId
                  AND RevokedAt IS NULL";

            await conn.ExecuteAsync(
                sql,
                new { SessionId = sessionId, UserId = userId }
            );
        }
    }
}
