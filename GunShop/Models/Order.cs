using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GunShop.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Display(Name = "Пользователь")]
        public virtual User? User { get; set; }

        [Required]
        [Display(Name = "Дата заказа")]
        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Общая сумма")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Статус")]
        [StringLength(20, ErrorMessage = "Статус не должен превышать 20 символов")]
        public string Status { get; set; } = "Новый";

        [Display(Name = "Адрес доставки")]
        [StringLength(200, ErrorMessage = "Адрес не должен превышать 200 символов")]
        public string? ShippingAddress { get; set; }

        [Display(Name = "Примечание")]
        [StringLength(500, ErrorMessage = "Примечание не должно превышать 500 символов")]
        public string? Note { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}