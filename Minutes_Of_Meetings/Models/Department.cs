using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}

