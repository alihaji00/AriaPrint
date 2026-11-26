using System.ComponentModel.DataAnnotations;

namespace AriaPrint.Models
{
    public class ForgotPasswordViewModel
    {
        // TODO: PhoneNumber الان string ـه. شماره رو مثل Login بخون:
        // if (!long.TryParse(model.PhoneNumber.Trim(), out long phoneNumber)) { ... }

        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "فرمت شماره موبایل اشتباه است")]
        public string PhoneNumber { get; set; } = "";
    }
}