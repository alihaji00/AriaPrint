using AriaPrint.DataAccess;
using AriaPrint.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AriaPrint.Models
{
    public class NewsViewModel
    {
        public News NewsPage { get; set; }
        public NewsViewModel(News news)
        {
            this.NewsPage = news;
        }
        public async Task<List<News>> GetNewsAsync()
        {
            NewsRepository NewsRepository = new();
            var NewsList = await NewsRepository.GetNewsAsync();
            return NewsList;
        }
    }
}