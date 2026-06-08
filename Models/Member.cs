using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Models
{
    public class Member:BaseEntity
    {
        [Required]
        [MaxLength(100),MinLength(2)]
        public string Name { get; set; }
        [Required]
        [MaxLength(100), MinLength(2)]
        public string Surname { get; set; }
        [Required]
        [MaxLength(100), MinLength(2)]
        public string Description { get; set; }
        public Position Position { get; set; }
        public int PositionId { get; set; }
        public string ImageUrl { get; set; }
    }
}
