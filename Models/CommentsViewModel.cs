using AriaPrint.DataAccess;
using AriaPrint.Entities;
using System.Collections.Generic;

namespace AriaPrint.Models
{
    public class CommentsViewModel
    {
        public Comment NewComment { get; set; } = new Comment();
        public List<Comment> CommentsList { get; set; } = new List<Comment>();

        public Answer NewAnswer { get; set; } = new Answer();
        public List<Answer> AnswersList { get; set; } = new List<Answer>();
    }
}