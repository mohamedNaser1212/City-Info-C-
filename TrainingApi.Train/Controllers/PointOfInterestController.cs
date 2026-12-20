using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using TrainingApi.Train.Controllers.Models;

namespace TrainingApi.Train.Controllers
{
    public class PointOfInterestController : ControllerBase
    {

        private readonly CitiesDataStore _cities;

        public PointOfInterestController(CitiesDataStore cities)
        {
            _cities = cities ?? throw new ArgumentNullException(nameof(cities));
        }

        [HttpGet("/{cityId}/PointOfInterest")]
        public ActionResult<IEnumerable<PointOfInterestDto>> GetPointOfInterest(int cityId)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }
            return Ok(city.PointsOfInterest);
        }

        [HttpGet("/{cityId}/PointOfInterest/ById")]
        public ActionResult<PointOfInterestDto> GetPointOfInterestById(int cityId, int pointOfInterestId)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
            if (point == null)
            {
                return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
            }
            return Ok(point);
        }

        [HttpPost("/{cityId}/PointOfInterest")]
        public ActionResult<PointOfInterestDto> PointOfInterestPut(int cityId, PointOfInterestCreateDto pointOfInterestCreateDto)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }

            var maxId = city.PointsOfInterest.Max(po => po.Id);
            var point = new PointOfInterestDto()
            {
                Id = ++maxId,
                Name = pointOfInterestCreateDto.Name,
                Description = pointOfInterestCreateDto.Description
            };
            city.PointsOfInterest.Add(point);
            return Ok(point);
        }

        [HttpPut("/{cityId}/PointOfInterest/Edit/{pointOfInterestId}")]
        public ActionResult<PointOfInterestDto> PointOfInterestPut(int cityId, int pointOfInterestId, PointOfInterestPutDto pointOfInterestPutDto)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
            if (point == null)
            {
                return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
            }

            point.Name = pointOfInterestPutDto.Name;
            point.Description = pointOfInterestPutDto.Description;

            return Ok(point);
        }
        [HttpPatch("/{cityId}/PointOfInterest/{pointOfInterestId}")]
        public ActionResult<PointOfInterestDto> PointOfInterestPatch(int cityId, int pointOfInterestId, JsonPatchDocument<PointOfInterestPutDto> pointOfInterestPutDto)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
            if (point == null)
            {
                return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
            }

            var tempPointOfInterestPutDto = new PointOfInterestPutDto()
            {
                Name = point.Name,
                Description = point.Description
            };

            pointOfInterestPutDto.ApplyTo(tempPointOfInterestPutDto, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            point.Name = tempPointOfInterestPutDto.Name;
            point.Description = tempPointOfInterestPutDto.Description;

            return Ok(point);
        }
        [HttpDelete("/{cityId}/PointOfInterest/{pointOfInterestId}")]
        public ActionResult<PointOfInterestDto> PointOfInterestDelete(int cityId, int pointOfInterestId)
        {
            var city = _cities.Cities.FirstOrDefault(city => city.Id == cityId);
            if (city == null)
            {
                return NotFound($"City with id {cityId} not found");
            }
            var point = city.PointsOfInterest.FirstOrDefault(po => po.Id == pointOfInterestId);
            if (point == null)
            {
                return NotFound($"pointOfInterestId with id {pointOfInterestId} not found");
            }

            city.PointsOfInterest.Remove(point);

            return NoContent();
        }
    }
}
