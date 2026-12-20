using AutoMapper;
using CityInfo.API.Entities;

namespace CityInfo.API.Controllers.Models.Profiles
{
    public class CityProfile :Profile
    {
        public CityProfile()
        {
            CreateMap<City, CityWithoutPointOfInterestDto>();// mapping from .. to ..
            CreateMap<City, CityDto>();// mapping from .. to ..
        }
    }
}
