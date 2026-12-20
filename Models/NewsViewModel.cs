using AriaPrint.Entities;
using System.Collections.Generic;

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