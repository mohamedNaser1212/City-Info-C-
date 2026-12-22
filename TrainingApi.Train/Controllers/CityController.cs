using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using TrainingApi.Train.Controllers.Models;
using TrainingApi.Train.Services;
using Microsoft.AspNetCore.Authorization;

namespace TrainingApi.Train.Controllers
{
    [Route("api/cities")]
    [Authorize]
    [ApiController]
    public class CityController : ControllerBase
    {

        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;
        const int maxPageSize = 20;
        public CityController(ICityInfoRepository cityInfoRepository, IMapper mapper)
        {
            _cityInfoRepository = cityInfoRepository ?? throw new ArgumentNullException(nameof(cityInfoRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterest>>> GetCities(
            string? name, string? searchQuery,
            int pageSize, int pageNumber
        )
        {
            if (pageSize > maxPageSize)
            {
                pageSize = maxPageSize;
            }
        var (cities,paginationMetaData) = await _cityInfoRepository.GetCities(name, searchQuery, pageSize, pageNumber);
            return Ok(_mapper.Map<IEnumerable<CityWithoutPointOfInterest>>(cities));
        }

        [HttpGet("/ById/{id}")]
        public async Task<IActionResult> GetCitiesById(int id, bool isWithPointOfInterest)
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
