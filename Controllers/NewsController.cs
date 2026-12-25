using AriaPrint.DataAccess;
using AriaPrint.Models;
using AriaPrint.Entities;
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
            var News = await _newsService.GetNewsByIdAsync(id);
            if (News==null)
            {
                return NotFound();
            }
            var Model = new NewsViewModel(News)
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

            return View(Model);
        }

        [Route("AllNews")]
        public async Task<IActionResult> AllNews()
        {
            var NewsList = await _newsService.GetNewsAsync();
            var Model = new AllNewsViewModel
            {
                News = NewsList
            };
            return View(Model);
        }
    }
}