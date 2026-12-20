using AutoMapper;
using CityInfo.API.Controllers.Models;
using CityInfo.API.Entities;
using CityInfo.API.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.API.Controllers
{

    [Route("api/city/{cityId}/pointsOfInterest")]
    [ApiController]
    public class PointOfInterestController : ControllerBase
    {

        private readonly ILogger<PointOfInterestController> _logger;
        private readonly IMailService _mailService;
        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;

        public PointOfInterestController(
            ILogger<PointOfInterestController> logger,
            IMailService mailService,
            ICityInfoRepository cityInfoRepository,
            IMapper mapper
        )
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
            _cityInfoRepository = cityInfoRepository ?? throw new ArgumentNullException(nameof(cityInfoRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PointOfInterestDto>>> GetPointsOfInterest(int cityId)
        {

            var cityExists = await _cityInfoRepository.CityExistsAsync(cityId);
            if (cityExists == false)
            {
                _logger.LogInformation($"City with id {cityId} not found when accessing points of interest.");
                return NotFound($"City with id {cityId} not found");
            }

            var pointOfInterestForACity = await _cityInfoRepository.GetPointsOfInterestForCityAsync(cityId);

            return Ok(_mapper.Map<IEnumerable<PointOfInterestDto>>(pointOfInterestForACity));

        }

        [HttpGet("{interestId}", Name = "GetPointOfInterest")]
        public async Task<ActionResult<PointOfInterestDto>> GetPointsOfInterestById(int cityId, int interestId)
        {
            var city = await _cityInfoRepository.GetCityAsync(cityId, false);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }

            var pointOfInterest = await _cityInfoRepository.GetPointOfInterestForCityAsync(cityId, interestId);
            if (pointOfInterest == null)
            {
                return NotFound($"Point of interest with id {interestId} not found");
            }
            return Ok(_mapper.Map<PointOfInterestDto>(pointOfInterest));
        }

        [HttpPost]
        public async Task<ActionResult<PointOfInterestDto>> CreatePointOfInterest(int cityId, PointOfInterestForCreationDto pointOfInterestDto)
        {

            //if (!ModelState.IsValid) // check on the validations for hte incomming pointOfInterestDto 
            //{
            //    return BadRequest();
            //}

            if (!await _cityInfoRepository.CityExistsAsync(cityId))
            {
                return NotFound($"City with id {cityId} not found");
            }

            var finalPointOfInterest = _mapper.Map<PointOfInterest>(pointOfInterestDto);

            await _cityInfoRepository.AddPointOfInterestForCityAsync(cityId, finalPointOfInterest);
            await _cityInfoRepository.SaveChangesAsync();

            var createdPointOfInterestToReturn = _mapper.Map<PointOfInterestDto>(finalPointOfInterest);

            return CreatedAtRoute(
                "GetPointOfInterest",//this is hte same name that i gave it in the name ion teh getInterest by id
                new
                {
                    cityId = cityId,
                    interestId = createdPointOfInterestToReturn.Id
                },
                createdPointOfInterestToReturn
             );
        }

        [HttpPut("{interestId}")]
        public async Task<ActionResult> UpdatePointOfInterest(int cityId, int interestId, PointOfInterestForUpdateDto pointOfInterestDto)
        {

            //if (!ModelState.IsValid) // check on the validations for hte incomming pointOfInterestDto 
            //{
            //    return BadRequest();
            //}

            if (!await _cityInfoRepository.CityExistsAsync(cityId))
            {
                return NotFound($"City with id {cityId} not found");
            }

            var pointOfInterest = await _cityInfoRepository.GetPointOfInterestForCityAsync(cityId, interestId);

            if (pointOfInterest == null)
            {
                return NotFound($"Point of interest with id {interestId} not found");
            }

            _mapper.Map(pointOfInterestDto, pointOfInterest);
            await _cityInfoRepository.SaveChangesAsync();

            //return Ok(pointOfInterestValue); in case i want to return the whole response
            return NoContent();
        }
        [HttpPatch("{interestId}")]
        public async Task<ActionResult<PointOfInterestDto>> PatchPointOfInterest(
            int cityId,
            int interestId,
            JsonPatchDocument<PointOfInterestForUpdateDto> patchDocument
           )
        {

            if (!await _cityInfoRepository.CityExistsAsync(cityId))
            {
                return NotFound($"City with id {cityId} not found");
            }
            // demo purpose only, should be done in the database with identity column
            var pointOfInterestValue = await _cityInfoRepository.GetPointOfInterestForCityAsync(cityId, interestId);
            if (pointOfInterestValue == null)
            {
                return NotFound($"Point of interest with id {interestId} not found");
            }

            var pointOfInterestToPatch = _mapper.Map<PointOfInterestForUpdateDto>(pointOfInterestValue);

            patchDocument.ApplyTo(pointOfInterestToPatch, ModelState);

            if (!ModelState.IsValid) // check on the validations for hte incomming pointOfInterestDto 
            {
                return BadRequest(ModelState);
            }

            _mapper.Map(pointOfInterestToPatch, pointOfInterestValue);

           await _cityInfoRepository.SaveChangesAsync();
            //return Ok(pointOfInterestValue); in case i want to return the whole response
            return NoContent();
        }

        [HttpDelete("DeletePoint/{pointId}")]
        public async Task<ActionResult> DeletePoint(int cityId, int pointId)
        {


            if (!await _cityInfoRepository.CityExistsAsync(cityId))
            {
                return NotFound($"City with id {cityId} not found");
            }
            // demo purpose only, should be done in the database with identity column
            var pointOfInterestValue = await _cityInfoRepository.GetPointOfInterestForCityAsync(cityId, pointId);

            if (pointOfInterestValue == null)
            {
                return NotFound($"Point of interest with id {pointId} not found");
            }



             _cityInfoRepository.DeletePointOfInterest(pointOfInterestValue);

            await _cityInfoRepository.SaveChangesAsync();

            //var city = await _cityInfoRepository.GetCityAsync(cityId, true);

            //city.PointsOfInterest.Remove(pointOfInterestValue);


            // i want to mimic the sending of an email when a point of interest is deleted so i will use the local mail service to send an email
            _mailService.Send("Point of interest deleted.", $"Point of interest {pointOfInterestValue.Name} with id {pointOfInterestValue.Id} was deleted.");
            return NoContent();

        }
    }
}
