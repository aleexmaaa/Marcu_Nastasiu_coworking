using System.ComponentModel.DataAnnotations;

namespace Marcu_Nastasiu_Coworking.Models
{
    public class Space
    {
        public int SpaceId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        [Required]
        public SpaceType Type { get; set; }
    }
}
