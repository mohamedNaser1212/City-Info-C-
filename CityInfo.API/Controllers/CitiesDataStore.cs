using CityInfo.API.Controllers.Models;

namespace CityInfo.API.Controllers
{
    public class CitiesDataStore
    {
        public List<CityDto> Cities { get; set; }
        //public static CitiesDataStore Current { get; } = new CitiesDataStore();//using the class as a singleton so that we can access it from anywhere in the application

        public CitiesDataStore()
        {

            Cities = new List<CityDto>() {
                new CityDto(){
                    Id=1,
                    Name="New York",
                    Description="The one with that big park.",
                    PointsOfInterest = new List<PointOfInterestDto>(){
                    new PointOfInterestDto(){
                        Id=1, Name="Central Park",
                        Description="The most visited urban park in the United States."
                   },
                      new PointOfInterestDto(){
                        Id=2, Name="Second Central Park",
                        Description="The most visited urban park in the United States."
                   },
                    } } ,
                new CityDto(){Id=2, Name="Los Angeles", Description="The one with that big park.",
                    PointsOfInterest = new List<PointOfInterestDto>() {
                           new PointOfInterestDto(){
                        Id=1, Name="Central Park",
                        Description="The most visited urban park in the United States."
                   },
                      new PointOfInterestDto(){
                        Id=2, Name="Second Central Park",
                        Description="The most visited urban park in the United States."
                   },



                    } },
                new CityDto(){
                    Id=3,
                    Name="Chicago",
                    Description="The one with that big park.",
                    PointsOfInterest = new List<PointOfInterestDto>() { new PointOfInterestDto() { Id = 4, Name = "Central Park", Description = "The most visited urban park in the United States." }, new PointOfInterestDto() { Id = 3, Name = "Second Central Park", Description = "The most visited urban park in the United States." }, } }

            };

        }
    }
}
