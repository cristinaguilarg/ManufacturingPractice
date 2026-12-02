using System.ComponentModel.DataAnnotations;

namespace ManufacturingApi.Models
{
    public class Customer : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(10)]
        public string CustomerCode { get; set; } = string.Empty;
    }
}
