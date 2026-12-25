using AriaPrint.DataAccess;
using AriaPrint.Models;
using Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class AnswersController : Controller
    {
        private readonly NewsRepository _newsService;
        private readonly CommentsRepository _commentService;
        private readonly AnswersRepository _answerService;
        public AnswersController(NewsRepository newsService, CommentsRepository commentService, AnswersRepository answerService)
        {
            _newsService = newsService;
            _commentService = commentService;
            _answerService = answerService;
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost]
        public async Task<IActionResult> Answers(NewAnswerInput input)
        {
            var parentComment = await _commentService.GetCommentByIdAsync(input.CommentId);
            if (parentComment.CommentId == 0) return NotFound();

            if (ModelState.IsValid && !string.IsNullOrWhiteSpace(input.Text))
            {
                // هر کامنت فقط یک پاسخ رسمی داره
                var alreadyAnswered = (await _answerService.GetAnswersAsync(input.CommentId)).Any();
                if (!alreadyAnswered)
                {
                    var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                    await _answerService.AddAnswerAsync(input.CommentId, input.Text.Trim(), adminId, Request.GetClientIpAddress());
                }
            }

            return RedirectToAction("News", "News", new { id = parentComment.NewsId });
        }

        //ToDo:
        //public IActionResult ToggleLike(){}
    }
}