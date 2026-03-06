using System.ComponentModel.DataAnnotations;

// Функция переноса данных в Item с ограниченным доступом(безопасность)
namespace Frames1.Models
{
    public class CreateItemDto
    {
        [Required(ErrorMessage = "Требуется имя!")]
        public string Name { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Цена не может быть отрицательной!")]
        public decimal Price { get; set; }
    }
}
