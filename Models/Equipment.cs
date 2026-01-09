using System.ComponentModel.DataAnnotations;

namespace Marcu_Nastasiu_Coworking.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public EquipmentCondition Condition { get; set; } = EquipmentCondition.Good;
    }
}
