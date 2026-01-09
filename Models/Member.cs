using System.ComponentModel.DataAnnotations;

namespace Marcu_Nastasiu_Coworking.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Phone must be 10-15 digits, optional +.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public Department Department { get; set; } = Department.None;
    }
}
