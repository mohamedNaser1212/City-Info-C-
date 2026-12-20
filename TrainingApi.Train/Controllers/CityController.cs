using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using TrainingApi.Train.Controllers.Models;
using TrainingApi.Train.Services;

namespace TrainingApi.Train.Controllers
{
    [Route("api/cities")]
    [ApiController]
    public class CityController : ControllerBase
    {

        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;
        public CityController(ICityInfoRepository cityInfoRepository, IMapper mapper)
        {
            _cityInfoRepository = cityInfoRepository ?? throw new ArgumentNullException(nameof(cityInfoRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterest>>> GetCities()
        {
            var _cities = await _cityInfoRepository.GetCities();
            return Ok(_mapper.Map<IEnumerable<CityWithoutPointOfInterest>>(_cities));
        }

        [HttpGet("/ById/{id}")]
        public async Task<IActionResult> GetCitiesById(int id,bool isWithPointOfInterest)
        {
            var result = await _cityInfoRepository.GetCity(id, isWithPointOfInterest);
            if (result == null)
            {
                return NotFound($"City with id {id} not found");
            }

            if (isWithPointOfInterest)
            {
                return Ok(_mapper.Map<CityDto>(result));
            }
            return Ok(_mapper.Map<CityWithoutPointOfInterest>(result));
        }

    }
}
