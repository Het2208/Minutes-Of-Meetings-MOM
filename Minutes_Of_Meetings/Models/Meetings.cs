using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Minutes_Of_Meetings.Models
{
    public class Meetings
    {
        [Key]
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Meeting Date is required")]
        [DataType(DataType.Date)]
        public DateTime MeetingDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please select a venue")]
        [Display(Name = "Meeting Venue")]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Please select a meeting type")]
        [Display(Name = "Meeting Type")]
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        // Display properties for the List view (filled via Joins)
        public string MeetingVenueName { get; set; }
        public string MeetingTypeName { get; set; }
        public string DepartmentName { get; set; }
        public string? MeetingDescription { get; set; }

        public string DocumentPath { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

        public bool isCancelled { get; set; }
        public DateTime? CancellationDateTime { get; set; }

        [StringLength(250, ErrorMessage = "Reason cannot exceed 250 characters")]
        public string CancellationReason { get; set; }

        [NotMapped]
        public IFormFile? File { get; set; }
    }
}