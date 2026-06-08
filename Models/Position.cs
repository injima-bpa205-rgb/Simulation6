using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Models
{
    public class Position:BaseEntity
    {
        [Required]
        [MaxLength(100),MinLength(2)]
        public string Name { get; set; }
        public List<Member> Member { get; set; }
    }
}
