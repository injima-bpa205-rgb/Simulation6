using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Areas.Admin.ViewModels.Position
{
    public class UpdatePositionVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100),MinLength(2)]
        public string Name { get; set; }
    }
}
