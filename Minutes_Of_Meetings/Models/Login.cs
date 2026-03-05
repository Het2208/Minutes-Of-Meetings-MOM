using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class Login
    {
        [Required]
        [Display(Name = "Username")]
        public string username { get; set; }

        [Required]
        [Display (Name = "Password")]
        public string password { get; set; }
    }
}
