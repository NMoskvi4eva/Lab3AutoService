using System.ComponentModel.DataAnnotations;

namespace Lab3AutoService.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Опишіть надану послугу")]
        public string? ServiceName { get; set; }

        [Range(1, 100000, ErrorMessage = "Ціна повинна бути додатною")]
        public decimal Price { get; set; }

        // Зовнішній ключ до таблиці Cars
        public int CarId { get; set; }
        public Car? Car { get; set; }
    }
}