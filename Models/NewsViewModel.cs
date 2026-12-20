using AriaPrint.DataAccess;
using AriaPrint.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AriaPrint.Models
{
    public class NewsViewModel
    {
        public News NewsPage { get; set; }
        public List<News> LatestNews { get; set; } = new List<News>();

        public NewsViewModel(News news)
        {
            this.NewsPage = news;
        }
    }
}