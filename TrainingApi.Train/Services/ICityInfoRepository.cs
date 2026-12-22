using System.Drawing;
using CityInfo.API.Services;
using TrainingApi.Train.Entity;

namespace TrainingApi.Train.Services
{
    public interface ICityInfoRepository
    {

       Task<(IEnumerable<City>, PaginationMetaData)>GetCities(string? name,string? searchQuery,int pageSize,int pageNumber);
        Task<City?> GetCity(int cityId, bool isWithPointOfInterest);

        Task<bool> IsCityExisted(int cityId);
        Task<IEnumerable<PointOfInterest>> GetPointsOfInterestsForACity(int cityId);
        Task<PointOfInterest?> GetPointOfInterestsForACity(int cityId, int pointOfInterestId);
        Task AddPointOfInterestsForACity(int cityId, PointOfInterest pointOfInterest);
        Task<bool> SaveChangesAsync();
        void DeletePointOfInterestAsync(PointOfInterest point);

    }
}
