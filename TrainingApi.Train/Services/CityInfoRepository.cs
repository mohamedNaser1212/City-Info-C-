using Microsoft.EntityFrameworkCore;
using TrainingApi.Train.DbContexts;
using TrainingApi.Train.Entity;

namespace TrainingApi.Train.Services
{
    public class CityInfoRepository : ICityInfoRepository
    {

        private readonly CityInfoDbContext _context;

        public CityInfoRepository(CityInfoDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<City>> GetCities()
        {
            return await _context.Cities.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<City?> GetCity(int cityId, bool isWithPointOfInterest)
        {
            return isWithPointOfInterest ?
                await _context.Cities.Include(c => c.PointsOfInterest)
                .Where(c => c.Id == cityId).FirstOrDefaultAsync()
                : await _context.Cities
                .Where(c => c.Id == cityId).FirstOrDefaultAsync();
        }

        public async Task<bool> isCityExisted(int cityId)
        {
            return await _context.Cities.AnyAsync(c => c.Id == cityId);

        }

    }
}
