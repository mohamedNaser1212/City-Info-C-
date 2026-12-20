using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainingApi.Train.Controllers.Models;

namespace TrainingApi.Train.Entity
{
    public class City
    {
        [Key]// to make the Id property as primary key for the entity framework
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }
        public ICollection<PointOfInterest> PointsOfInterest { get; set; } = new List<PointOfInterest>();// the entity framework will automatically create a foreign key relationship between the City and PointOfInterest entities based on the navigation property

        public City(string name)
        {
            Name = name;
        }
    }
}
