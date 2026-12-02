using System.ComponentModel.DataAnnotations;

namespace ManufacturingApi.Models
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public bool Enabled { get; set; } = true;
        [Required]
        public DateTime Updated { get; set; } = DateTime.Now;
        [MaxLength(50)]
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
