using AutoMapper;
using TrainingApi.Train.Entity;

namespace TrainingApi.Train.Controllers.Models.Profiles
{
    public class CityProfile:Profile
    {

        public CityProfile()
        {
            CreateMap<City, CityWithoutPointOfInterest>();
            CreateMap<City, CityDto>();
        }
    }
}
