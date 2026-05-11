using System.ComponentModel.DataAnnotations;
namespace ASC.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email hoặc Tên đăng nhập")]
        
        [Display(Name = "Email hoặc Username")]
        public string Email { get; set; } // Bạn có thể đổi tên thành UserNameOrEmail cho rõ nghĩa

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
