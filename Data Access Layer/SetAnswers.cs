using AriaPrint.Repository;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AriaPrint.Data_Access_Layer
{
    public class SetAnswers
    {
        ClassSQL db = new();
        public async Task<List<Answer>> GetAnswersAsync(int commentId)
        {
            var Result = await db.SelectAsync<Answer>(@"
            SELECT TOP (1000) [AnswerId]
            ,[Text]
            ,[Date]
            ,[LikesCount]
            ,[IsDelete]
            ,[DeleteTime]
            ,[IP]
            ,[Admin]
            FROM [AriaPrintDB].[dbo].[AnswersTbl]
            WHERE [AnswerId] = @CommentId AND (IsDelete = 0 OR IsDelete IS NULL)",
            new { CommentId = commentId });

            return Result.ToList();
        }
        public async Task<int> AddAnswerAsync(Answer answer, string? ip)
        {
            var insertData = new
            {
                answer.AnswerId,
                answer.Text,
                Date = DateTime.Now.ToPersianDateTimeNumber(),
                LikesCount = 0,
                IP = ip,
                Admin = (string?)null
            };

            return await db.InsertDynamicAsync("AnswersTbl", insertData);
        }

        public async Task<List<Answer>> GetAnswersByCommentsAsync(IEnumerable<int> commentIds)
        {
            var ids = commentIds.ToArray();
            if (ids.Length == 0) return new List<Answer>();

            var Result = await db.SelectAsync<Answer>(@"
                SELECT [AnswerId], [Text], [Date], [LikesCount], [IsDelete],
                       [DeleteTime], [IP], [Admin]
                FROM [AriaPrintDB].[dbo].[AnswersTbl]
                WHERE [AnswerId] IN @CommentIds AND (IsDelete = 0 OR IsDelete IS NULL)",
                new { CommentIds = ids }
            );

            return Result.ToList();
        }
    }
}
