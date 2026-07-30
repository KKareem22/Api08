using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Talabat.Application.Dtos.Identity
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required"), EmailAddress]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = default!;

    }
}
