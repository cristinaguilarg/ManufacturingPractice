using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManufacturingApi.Models
{
    public class WIP : BaseEntity
    {
        [Required, MaxLength(30)]
        public string SerialNumber { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public string WorkOrder { get; set; } = string.Empty;
        [Required]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        [Required, MaxLength(30)]
        public string PartNumber { get; set; } = string.Empty;
        [Required, MaxLength(20)]
        public string Operation { get; set; } = "Assembly";
        [Required, MaxLength(20)]
        public string Status { get; set; } = "In Process"; 
        public ICollection<WipRawMaterial> WipRawMaterials { get; set; } = new List<WipRawMaterial>();
    }

    public class WipRawMaterial : BaseEntity
    {
        [Required]
        public int WipId { get; set; }
        public WIP? Wip { get; set; }
        [Required]
        public int RawMaterialId { get; set; }
        public RawMaterial? RawMaterial { get; set; }
        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal QuantityUsed { get; set; }
    }
}
