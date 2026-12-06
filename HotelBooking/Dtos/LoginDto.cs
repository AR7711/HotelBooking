using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email can't be empty")]
        [EmailAddress(ErrorMessage = "This is not an email")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password can't be empty")]
        public string Password { get; set; } = string.Empty;
    }
}
