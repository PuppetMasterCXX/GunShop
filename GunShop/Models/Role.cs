using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GunShop.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название роли")]
        [Display(Name = "Название роли")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Название роли должно содержать от 2 до 30 символов")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [StringLength(200, ErrorMessage = "Описание не должно превышать 200 символов")]
        public string Description { get; set; } = string.Empty;

        [JsonIgnore]
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}