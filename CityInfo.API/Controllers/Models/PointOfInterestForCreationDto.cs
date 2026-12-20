using System.ComponentModel.DataAnnotations;

namespace CityInfo.API.Controllers.Models
{
    public class PointOfInterestForCreationDto
    {
        [Required(ErrorMessage ="Please write teh name field")]// in case i want to customize the required error message
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
