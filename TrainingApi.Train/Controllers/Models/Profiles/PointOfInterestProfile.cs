using AutoMapper;
using System.Drawing;
using TrainingApi.Train.Entity;

namespace TrainingApi.Train.Controllers.Models.Profiles
{
    public class PointsOfInterestProfile : Profile
    {

        public PointsOfInterestProfile()
        {
            CreateMap<PointOfInterest, PointOfInterestDto>();
            CreateMap<PointOfInterestCreateDto, PointOfInterest>();
            // CreateMap<City, CityDto>();
        }
    }
}