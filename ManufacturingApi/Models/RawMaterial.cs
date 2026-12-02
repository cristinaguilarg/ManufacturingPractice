using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManufacturingApi.Models
{
    public class RawMaterial : BaseEntity
    {
        [Required, MaxLength(30)]
        public string PartNumber { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal OnHandQty { get; set; }
        [Required, MaxLength(5)]
        public string UnitOfMeasure { get; set; } = "EA";
    }
}
