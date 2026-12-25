using AriaPrint.Entities;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class CommentsRepository
    {
        private readonly ClassSQL db;
        public CommentsRepository(ClassSQL db) { this.db = db; }

        public async Task<List<Comment>> GetCommentsAsync(int newsId)
        {
            var Result = await db.SelectAsync<Comment>(@"
            SELECT TOP (1000) [CommentId]
            ,[FullName]
            ,[PhoneNumber]
            ,[Text]
            ,[NewsId]
            ,[Date]
            ,[LikesCount]
            ,[IP]
            ,[IsDelete]
            ,[DeleteTime]
            ,[Admin]
            FROM [AriaPrintDB].[dbo].[CommentsTbl]
            WHERE [NewsId] = @NewsId AND (IsDelete = 0 OR IsDelete IS NULL)",
            new { NewsId = newsId });

            return Result.ToList();
        }
        public async Task<int> AddCommentAsync(Comment comment, string? ip)
        {
            var insertData = new
            {
                comment.FullName,
                comment.PhoneNumber,
                comment.Text,
                comment.NewsId,
                Date = DateTime.Now.ToPersianDateTimeNumber(),
                LikesCount = 0,
                IP = ip,
                Admin = (string?)null
            };

            return await db.InsertDynamicAsync("CommentsTbl", insertData);
        }
        public async Task<Comment> GetCommentByIdAsync(int id)
        {
            var Result = await db.SelectAsync<Comment>(@"
            SELECT TOP (1) [CommentId]
            ,[FullName]
            ,[PhoneNumber]
            ,[Text]
            ,[NewsId]
            ,[Date]
            ,[LikesCount]
            ,[IP]
            ,[IsDelete]
            ,[DeleteTime]
            ,[Admin]
            FROM [AriaPrintDB].[dbo].[CommentsTbl]
            WHERE [CommentId] = @CommentId AND (IsDelete = 0 OR IsDelete IS NULL)",
            new { CommentId = id });

            return Result.FirstOrDefault() ?? new Comment();
        }
        public async Task<int> DeleteCommentAsync(int commentId)
        {
            return await db.UpdateDynamicAsync(
                "CommentsTbl",
                new { IsDelete = 1, DeleteTime = DateTime.Now.ToPersianDateTimeNumber() },
                new { CommentId = commentId });
        }
    }
}
