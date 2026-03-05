using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingMember
    {
        public int MeetingMemberID { get; set; }

        [Required]
        public int MeetingID { get; set; }

        [Required]
        public int StaffID { get; set; }

        public bool IsPresent { get; set; }

        public string? Remarks { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        public string MeetingTypeName { get; set; }

        public string StaffName { get; set; }
    }
}