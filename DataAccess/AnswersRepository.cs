using AriaPrint.Entities;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class AnswersRepository
    {
        private readonly ClassSQL db;
        public AnswersRepository(ClassSQL db) { this.db = db; }
        public async Task<List<Answer>> GetAnswersAsync(int commentId)
        {
            var Result = await db.SelectAsync<Answer>(@"
            SELECT TOP (1000) [CommentId]
            ,[Text]
            ,[Date]
            ,[LikesCount]
            ,[IsDelete]
            ,[DeleteTime]
            ,[IP]
            ,[Admin]
            FROM [AriaPrintDB].[dbo].[AnswersTbl]
            WHERE [CommentId] = @CommentId AND (IsDelete = 0 OR IsDelete IS NULL)",
            new { CommentId = commentId });

            return Result.ToList();
        }
        public async Task<int> AddAnswerAsync(int commentId, string text, int adminId, string? ip)
        {
            var insertData = new
            {
                CommentId = commentId,
                Text = text,
                Date = DateTime.Now.ToPersianDateTimeNumber(),
                LikesCount = 0,
                IP = ip,
                Admin = adminId
            };

            return await db.InsertDynamicAsync("AnswersTbl", insertData);
        }

        public async Task<List<Answer>> GetAnswersByCommentsAsync(IEnumerable<int> commentIds)
        {
            var ids = commentIds.ToArray();
            if (ids.Length == 0) return new List<Answer>();

            var Result = await db.SelectAsync<Answer>(@"
                SELECT [CommentId], [Text], [Date], [LikesCount], [IsDelete],
                       [DeleteTime], [IP], [Admin]
                FROM [AriaPrintDB].[dbo].[AnswersTbl]
                WHERE [CommentId] IN @CommentIds AND (IsDelete = 0 OR IsDelete IS NULL)",
                new { CommentIds = ids }
            );

            return Result.ToList();
        }
    }
}
