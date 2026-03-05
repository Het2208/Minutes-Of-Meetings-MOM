using System;
using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class Meetings
    {
        [Key]
        public int MeetingID { get; set; }

        public DateTime MeetingDate { get; set; }

        [Required]
        public int MeetingVenueID { get; set; }

        [Required]
        public int MeetingTypeID { get; set; }

        [Required]
        public int DepartmentID { get; set; }

        public string MeetingVenueName { get; set; }

        public string MeetingTypeName { get; set; }

        public string DepartmentName { get; set; }

        public string MeetingDescription { get; set; }

        public string DocumentPath { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        public bool isCancelled { get; set; }

        public DateTime? CancellationDateTime { get; set; }

        public string CancellationReason { get; set; }
    }
}