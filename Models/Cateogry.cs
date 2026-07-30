using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(100)]
        public string? CategoryName { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }
    }
}