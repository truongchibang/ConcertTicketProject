using System.ComponentModel.DataAnnotations;

namespace ConcertTicketProject.ViewModels
{
    public class AuthViewModel
    {
        [Required(ErrorMessage = "Email bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu bắt buộc")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Mật khẩu ít nhất 8 ký tự")]
        public string Password { get; set; }
    }
}
