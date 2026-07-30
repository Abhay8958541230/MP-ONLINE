using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models
{
    public class LibrarianModel
    {
        public int LibrarianId { get; set; }

        [Required(ErrorMessage = "Librarian Name is required.")]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(20, 70, ErrorMessage = "Age must be between 20 and 70.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Phone Number is required.")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Enter a valid 10-digit phone number.")]
        public string? Phone { get; set; }
    }
}