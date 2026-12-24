using System.ComponentModel.DataAnnotations;

namespace AriaPrint.Models
{
    public class NewAnswerInput
    {
        public int CommentId { get; set; }

        [Required, StringLength(1000)]
        public string Text { get; set; } = "";
    }
}