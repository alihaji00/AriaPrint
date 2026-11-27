using AriaPrint.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AriaPrint.DataAccess
{
    public class SetAllNewsPage
    {
        public async Task<List<News>> GetNewsList()
        {
            var News = new SetNews();
            var NewsList = await News.GetNewsAsync();
            return NewsList;
        }
    }
}