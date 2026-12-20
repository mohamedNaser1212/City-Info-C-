using System.ComponentModel.DataAnnotations;

namespace TrainingApi.Train.Controllers.Models
{
    public class PointOfInterestCreateDto
    {
        [Required(ErrorMessage = "NAME IS REQUIRED")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;


        public string? Description { get; set; }
    }
}
