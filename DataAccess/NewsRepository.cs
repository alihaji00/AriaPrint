using AriaPrint.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class NewsRepository
    {
        private readonly ClassSQL db;
        public NewsRepository(ClassSQL db) { this.db = db; }

        public async Task<List<News>> GetNewsAsync()
        {
            var listOfNews = new List<News>();

            var Result = await db.SelectAsync<News>(@"
        SELECT TOP (1000) [Id] ,[Content] ,[IsNew] ,[PictureUrl] ,[Summary]
        ,[PageUrl] ,[Title] ,[Category] ,[Author] ,[ReleaseDate]
        ,[Documents] AS DocumentsJson
        ,[Conditions] AS ConditionsJson
        ,[deadline]
        FROM [AriaPrintDB].[dbo].[NewsTbl]");

            foreach (var item in Result)
            {
                listOfNews.Add(item);
            }

            return listOfNews;
        }

        public async Task<News?> GetNewsByIdAsync(int id)
        {
            return await db.SelectOneAsync<News>(@"
        SELECT [Id], [Content], [IsNew], [PictureUrl], [Summary], [PageUrl],
        [Title], [Category], [Author], [ReleaseDate],
        [Documents] AS DocumentsJson,
        [Conditions] AS ConditionsJson,
        [deadline]
        FROM [AriaPrintDB].[dbo].[NewsTbl]
        WHERE [Id] = @Id",
                new { Id = id }
            );
        }

        public async Task<List<News>> GetLatestNewsAsync(int count, int excludeId)
        {
            var result = await db.SelectAsync<News>(@"
        SELECT TOP (@Count) [Id], [PictureUrl], [Category], [Title], [ReleaseDate]
        FROM [AriaPrintDB].[dbo].[NewsTbl]
        WHERE [Id] <> @ExcludeId
        ORDER BY [Id] DESC",
                new { Count = count, ExcludeId = excludeId });

            return result.ToList();
        }
    }
}
