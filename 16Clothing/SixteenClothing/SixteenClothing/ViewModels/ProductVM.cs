using System.ComponentModel.DataAnnotations;

namespace SixteenClothing.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Məhsulun adı mütləqdir.")]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Qiymət mütləqdir.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Şəkil boş qala bilməz! Bir şəkil seçin.")]
        public IFormFile Image { get; set; } = null!;

        public string ImagePath { get; set; } = string.Empty;

        public int StarCount { get; set; }
        public int ReviewCount { get; set; }
    }
}
