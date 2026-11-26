using AriaPrint.Data_Access_Layer;
using AriaPrint.Repository;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AriaPrint.BL
{
    public class FindNewsPageById
    {
        public int PageId { get; set; }

        public FindNewsPageById(int Id)
        {
            this.PageId = Id;
        }

        public async Task<News?> GetNews()
        {
            SetNews SetNews = new();
            return await SetNews.GetNewsByIdAsync(PageId);
        }
    }
}