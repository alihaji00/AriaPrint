using AriaPrint.BL;
using AriaPrint.DataAccess;
using AriaPrint.Models;
using AriaPrint.Entity;
using Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class AnswersController : Controller
    {
        private readonly CommentsRepository _commentService = new CommentsRepository();
        private readonly AnswersRepository _answerService = new AnswersRepository();

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost]
        public async Task<IActionResult> Answers(Answer newAnswer)
        {
            var parentComment = await _commentService.GetCommentByIdAsync(newAnswer.AnswerId);
            if (parentComment.CommentId == 0) return NotFound();

            if (ModelState.IsValid)
            {
                string ip = Request.GetClientIpAddress();
                await _answerService.AddAnswerAsync(newAnswer, ip);
            }

            return RedirectToAction("News", "News", new { id = parentComment.NewsId });
        }

        //ToDo:
        //public IActionResult ToggleLike(){}
    }
}