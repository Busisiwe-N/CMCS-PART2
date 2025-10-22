using System;
using System.ComponentModel.DataAnnotations;


namespace CMCS.Models
{
    public enum ClaimStatus { Pending, Approved, Rejected }
    public class Claim
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        public int HoursWorked { get; set; }
        [Required]
        public decimal HourlyRate { get; set; }
        public string Notes { get; set; }

        public string DocumentPath { get; set; }
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
