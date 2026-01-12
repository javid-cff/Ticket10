using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SixteenClothing.Models
{
    public class Product : BaseEntity
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string Name { get; set; } = null!;
        [MaxLength(70)]
        [MinLength(10)]
        public string? Description { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Required]
        [MaxLength(100)]
        public string ImagePath { get; set; } = null!;
        [Range(0, 5)]
        public int StarCount { get; set; }
        [Range(0, int.MaxValue)]
        public int ReviewCount { get; set; }
    }
}
