using AriaPrint.DataAccess;
using AriaPrint.Entities;
using AriaPrint.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class NewsController : Controller
    {
        private readonly NewsRepository _newsService;
        private readonly CommentsRepository _commentService;
        private readonly AnswersRepository _answerService;
        public NewsController(NewsRepository newsService, CommentsRepository commentService, AnswersRepository answerService)
        {
            _newsService = newsService;
            _commentService = commentService;
            _answerService = answerService;
        }

        [Route("News/{id}")]
        public async Task<IActionResult> News(int id)
        {
            var newsItem = await _newsService.GetNewsByIdAsync(id);
            if (newsItem == null)
            {
                return NotFound();
            }
            var modelItem = new NewsViewModel(newsItem)
            {
                LatestNews = await _newsService.GetLatestNewsAsync(20, id)
            };

            var comments = await _commentService.GetCommentsAsync(id);
            var answers = await _answerService.GetAnswersByCommentsAsync(comments.Select(C => C.CommentId));


            ViewData["CommentsModel"] = new CommentsViewModel
            {
                CommentsList = comments,
                NewComment = new Comment { NewsId = id },
                AnswersList = answers,
                NewAnswer = new Answer { CommentId = 0, Text = "" }
            };

            return View(modelItem);
        }

        [Route("AllNews")]
        public async Task<IActionResult> AllNews()
        {
            var listOfNews = await _newsService.GetNewsAsync();
            var modelItem = new AllNewsViewModel
            {
                News = listOfNews
            };
            return View(modelItem);
        }
    }
}