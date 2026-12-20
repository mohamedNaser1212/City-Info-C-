using TrainingApi.Train.Entity;

namespace TrainingApi.Train.Services
{
    public interface ICityInfoRepository
    {

        Task<IEnumerable<City>> GetCities();
        Task<City?> GetCity(int cityId, bool isWithPointOfInterest);

        Task<bool> isCityExisted(int cityId);
    }
}
