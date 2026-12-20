using AutoMapper;
using CityInfo.API.Controllers.Models;
using CityInfo.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.ConstrainedExecution;

namespace CityInfo.API.Controllers
{

    [ApiController]
    //[Route("api/cities")]
    //=
    [Route("api/[controller]")]// it takes teh name before the controller whitch is Cities
    public class CitiesController : ControllerBase
    {
        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;

        public CitiesController(ICityInfoRepository cityInfoRepository, IMapper mapper)
        {
            _cityInfoRepository = cityInfoRepository ?? throw new ArgumentNullException(nameof(cityInfoRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }


        //    [HttpGet("api/cities")] i can make this if this endPoint name is this but if i have a controller that has common name at first of the endPoint so put it in hte rout 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterestDto>>> GetCities()
        {
            var cities = await _cityInfoRepository.GetCitiesAsync();
        
            return Ok(_mapper.Map<IEnumerable<CityWithoutPointOfInterestDto>>(cities));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingleCities(int id,bool includePointsOfInterest)
        {
            var result = await _cityInfoRepository.GetCityAsync(id, includePointsOfInterest);
            if (result == null)
            {
                return NotFound($"City with id {id} not found");
            }
            if (includePointsOfInterest) {
                return Ok(_mapper.Map<CityDto>(result));
            }
            return Ok(_mapper.Map<CityWithoutPointOfInterestDto>(result));
        }

    }
}
