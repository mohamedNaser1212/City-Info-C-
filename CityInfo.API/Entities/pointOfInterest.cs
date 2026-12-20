using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CityInfo.API.Entities
{
    public class PointOfInterest
    {
        [Key]// to make the Id property as primary key for the entity framework
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        [ForeignKey("CityId")]
        public City? city { get; set; }

        public int CityId { get; set; }// this property will be used by the entity framework to create a foreign key relationship between the PointOfInterest and City entities

        public PointOfInterest(string name)
        {
            Name = name;
        }
    }
}
