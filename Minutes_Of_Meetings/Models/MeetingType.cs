using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingType
    {
        [Key]
        public int MeetingTypeID { get; set; }
        [Required]
        [Display(Name = "Meeting Name")]
        public string MeetingTypeName { get; set; }
        public string? Remarks { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
