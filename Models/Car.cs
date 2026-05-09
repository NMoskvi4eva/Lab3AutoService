using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab3AutoService.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть марку авто")]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Вкажіть держ. номер")]
        public string? LicensePlate { get; set; }

        // Навігаційна властивість: одне авто має багато замовлень
        public List<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    }
}