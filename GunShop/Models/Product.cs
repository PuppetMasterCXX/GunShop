using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GunShop.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название товара")]
        [Display(Name = "Название")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите описание товара")]
        [Display(Name = "Описание")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Описание должно содержать от 10 до 1000 символов")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите цену")]
        [Range(0.01, 999999.99, ErrorMessage = "Цена должна быть от 0.01 до 999999.99")]
        [Display(Name = "Цена")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Display(Name = "Количество на складе")]
        [Range(0, 9999, ErrorMessage = "Количество должно быть от 0 до 9999")]
        public int Stock { get; set; }

        [Display(Name = "Категория")]
        [StringLength(50, ErrorMessage = "Категория не должна превышать 50 символов")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Изображение")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Калибр")]
        public string? Caliber { get; set; }

        [Display(Name = "Страна производства")]
        public string? Country { get; set; }

        [Display(Name = "Год выпуска")]
        [Range(1800, 2026, ErrorMessage = "Год выпуска должен быть от 1800 до 2026")]
        public int? Year { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}