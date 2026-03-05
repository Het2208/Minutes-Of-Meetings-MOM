using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingStaff
    {
        [Key]
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentID { get; set; }

        public string? DepartmentName { get; set; }

        [Required(ErrorMessage = "Staff Name is required")]
        public string StaffName { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be 10 digits.")]
        public string MobileNo { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string EmailAddress { get; set; }

        public string? Remarks { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        public IFormFile StaffImage { get; set; }

    }
}