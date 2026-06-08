using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Areas.Admin.ViewModels.Position
{
    public class CreatePositionVM
    {
        [Required]
        [MaxLength(100),MinLength(2)]
        public string Name { get; set; }
    }
}
