using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using Microsoft.AspNetCore.Authorization;
using TrainingApi.Train.Controllers.Models;
using TrainingApi.Train.DbContexts;
using TrainingApi.Train.Entity;
using TrainingApi.Train.Services;

namespace TrainingApi.Train.Controllers
{
    [Route("api/cities")]
    [Authorize]
    [ApiController]
    public class PointOfInterestController : ControllerBase
    {

        private readonly ICityInfoRepository _cityRepo;
        private readonly IMapper _mapper;

        public PointOfInterestController(ICityInfoRepository cities, IMapper mapper)
        {
            _cityRepo = cities ?? throw new ArgumentNullException(nameof(cities));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("/{cityId}/PointOfInterest")]
        public async Task<ActionResult<IEnumerable<PointOfInterestDto>>> GetPointOfInterest(int cityId)
        {
            var city = await _cityRepo.IsCityExisted(cityId);
            if (city == false)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = await _cityRepo.GetPointsOfInterestsForACity(cityId);

            return Ok(_mapper.Map<IEnumerable<PointOfInterestDto>>(point));
        }

        [HttpGet(
            "/{cityId}/PointOfInterest/{pointOfInterestId}",
            Name = "GetPointOfInterest"
        )]
        public async Task<ActionResult<PointOfInterestDto>> GetPointOfInterestById(
            int cityId,
            int pointOfInterestId)
        {
            var city = await _cityRepo.IsCityExisted(cityId);

            if (!city)
            {
                return NotFound($"City with id {cityId} not found");
            }

            var point = await _cityRepo.GetPointOfInterestsForACity(
                cityId,
                pointOfInterestId
            );

            if (point == null)
            {
                return NotFound(
                    $"PointOfInterest with id {pointOfInterestId} not found"
                );
            }

            return Ok(_mapper.Map<PointOfInterestDto>(point));
        }
        [HttpPost("/{cityId}/PointOfInterest")]
        public async Task<ActionResult<PointOfInterestDto>> PointOfInterestPut(
       int cityId,
       PointOfInterestCreateDto pointOfInterestCreateDto)
        {
            var city = await _cityRepo.IsCityExisted(cityId);

            if (!city)
            {
                return NotFound($"City with id {cityId} not found");
            }

            var finalPoint = _mapper.Map<PointOfInterest>(pointOfInterestCreateDto);

            await _cityRepo.AddPointOfInterestsForACity(cityId, finalPoint);

            await _cityRepo.SaveChangesAsync();

            var pointDto = _mapper.Map<PointOfInterestDto>(finalPoint);

            return CreatedAtRoute(
                "GetPointOfInterest",
                new
                {
                    cityId = cityId,
                    pointOfInterestId = finalPoint.Id
                },
                pointDto
            );
        }
        // [HttpPut("/{cityId}/PointOfInterest/Edit/{pointOfInterestId}")]
        // public ActionResult<PointOfInterestDto> PointOfInterestPut(int cityId, int pointOfInterestId, PointOfInterestPutDto pointOfInterestPutDto)
        // {
        //     var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
        //     if (city == null)
        //     {
        //         return NotFound($"City with id {cityId} not found");
        //     }
        //     var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
        //     if (point == null)
        //     {
        //         return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
        //     }

        //     point.Name = pointOfInterestPutDto.Name;
        //     point.Description = pointOfInterestPutDto.Description;

        //     return Ok(point);
        // }
        // [HttpPatch("/{cityId}/PointOfInterest/{pointOfInterestId}")]
        // public ActionResult<PointOfInterestDto> PointOfInterestPatch(int cityId, int pointOfInterestId, JsonPatchDocument<PointOfInterestPutDto> pointOfInterestPutDto)
        // {
        //     var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
        //     if (city == null)
        //     {
        //         return NotFound($"City with id {cityId} not found");
        //     }
        //     var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
        //     if (point == null)
        //     {
        //         return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
        //     }

        //     var tempPointOfInterestPutDto = new PointOfInterestPutDto()
        //     {
        //         Name = point.Name,
        //         Description = point.Description
        //     };

        //     pointOfInterestPutDto.ApplyTo(tempPointOfInterestPutDto, ModelState);

        //     if (!ModelState.IsValid)
        //     {
        //         return BadRequest(ModelState);
        //     }

        //     point.Name = tempPointOfInterestPutDto.Name;
        //     point.Description = tempPointOfInterestPutDto.Description;

        //     return Ok(point);
        // }
        [HttpDelete("/{cityId}/PointOfInterest/{pointOfInterestId}")]
        public async Task<ActionResult> PointOfInterestDelete(int cityId, int pointOfInterestId)
        {
            var city = await _cityRepo.IsCityExisted(cityId);
            if (city == false)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = await _cityRepo.GetPointOfInterestsForACity(
                 cityId, pointOfInterestId
            );
            if (point == null)
            {
                return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
            }


            _cityRepo.DeletePointOfInterestAsync(point);
            await _cityRepo.SaveChangesAsync();
            return NoContent();
        }
    }
}
