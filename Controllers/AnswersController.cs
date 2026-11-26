using AriaPrint.BL;
using AriaPrint.Data_Access_Layer;
using AriaPrint.Models;
using AriaPrint.Repository;
using Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class AnswersController : Controller
    {
        private readonly SetComments _commentService = new SetComments();
        private readonly SetAnswers _answerService = new SetAnswers();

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