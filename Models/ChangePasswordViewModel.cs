using System.ComponentModel.DataAnnotations;

namespace AriaPrint.Models
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "رمز فعلی را وارد کنید")]
        public string CurrentPassword { get; set; } = "";

        [Required(ErrorMessage = "رمز جدید را وارد کنید")]
        [MinLength(8,ErrorMessage = "رمز باید حداقل 8 کاراکتر باشد")]
        [MaxLength(100,ErrorMessage = "رمز باید حداکثر 100 کاراکتر باشد")]
        public string NewPassword { get; set; } = "";

        [Compare(nameof(NewPassword), ErrorMessage = "تکرار رمز یکسان نیست")]
        public string ConfirmPassword { get; set; } = "";
    }
}
