using System.ComponentModel.DataAnnotations;

namespace CuaHangThuCungN6.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "user"; // user / admin

        // Một người có thể có nhiều thú cưng
        public ICollection<Pet>? Pets { get; set; }
    }
}
