using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Student Name is required.")]
        [StringLength(100)]
        public string? StudentName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [RegularExpression(
    @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$",
    ErrorMessage = "Enter a valid email address (e.g. abc@gmail.com).")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required.")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Enter a valid 10-digit phone number.")]
        public string? Phone { get; set; }
    }
}