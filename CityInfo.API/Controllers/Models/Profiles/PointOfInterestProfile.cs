using AutoMapper;
using CityInfo.API.Entities;

namespace CityInfo.API.Controllers.Models.Profiles
{
    public class PointOfInterestProfile : Profile
    {

        public PointOfInterestProfile()
        {
            CreateMap<PointOfInterest, PointOfInterestDto>();
            CreateMap<PointOfInterestForCreationDto, PointOfInterest>();
            CreateMap<PointOfInterestForUpdateDto, PointOfInterest>();
            CreateMap<PointOfInterestDto, PointOfInterestForUpdateDto>();
        }

    }
}
