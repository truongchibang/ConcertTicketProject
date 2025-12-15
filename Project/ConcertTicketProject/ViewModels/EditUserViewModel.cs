using System.ComponentModel.DataAnnotations;

namespace ConcertTicketProject.ViewModels
{
    public class EditUserViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Vai trò hiện tại")]
        public int CurrentRoleId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò mới")]
        [Display(Name = "Vai trò mới")]
        public int NewRoleId { get; set; }

        [Display(Name = "Trạng thái tài khoản")]
        public bool IsActive { get; set; }
    }
}
