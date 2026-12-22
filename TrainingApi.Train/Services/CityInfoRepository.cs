using Microsoft.EntityFrameworkCore;
using TrainingApi.Train.Controllers.Models;
using TrainingApi.Train.DbContexts;
using TrainingApi.Train.Entity;
using CityInfo.API.Services;

namespace TrainingApi.Train.Services
{
    public class CityInfoRepository : ICityInfoRepository
    {

        private readonly CityInfoDbContext _context;

        public CityInfoRepository(CityInfoDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddPointOfInterestsForACity(int cityId, PointOfInterest pointOfInterest)
        {
            var city = await GetCity(cityId, false);
            if (city != null)
            {
                city.PointsOfInterest.Add(pointOfInterest);
            }
        }

        public async void DeletePointOfInterestAsync(PointOfInterest point)
        {
          _context.Remove(point);
        }

        public async Task<IEnumerable<City>> GetCities()
        {

            return await _context.Cities.OrderBy(c => c.Name).ToListAsync();
        }
        public async Task<(IEnumerable<City>, PaginationMetaData)> GetCities(
            string? name, string? searchQuery,
             int pageSize, int pageNumber
            )
        {
            IQueryable<City> collection = _context.Cities as IQueryable<City>;

            if (!string.IsNullOrEmpty(name))
            {
                name = name.Trim();
              collection =  collection.Where(c => c.Name == name);

            }
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();
              collection =  collection.Where(c => c.Name.Contains(searchQuery));

            }


            var totalItemCount = await collection.CountAsync();
            var paginationMetaData = new PaginationMetaData(
            totalItemCount, pageSize, pageNumber
            );

            var collectionToReturn = await collection.OrderBy(c => c.Name)
          .Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToListAsync();

            return (collectionToReturn, paginationMetaData);
        }

        public async Task<City?> GetCity(int cityId, bool isWithPointOfInterest)
        {
            return isWithPointOfInterest ?
                await _context.Cities.Include(c => c.PointsOfInterest)
                .Where(c => c.Id == cityId).FirstOrDefaultAsync()
                : await _context.Cities
                .Where(c => c.Id == cityId).FirstOrDefaultAsync();
        }

        public async Task<PointOfInterest?> GetPointOfInterestsForACity(int cityId, int pointOfInterestId)
        {
            return await _context.PointOfInterests.Where(p => p.CityId == cityId && p.Id == pointOfInterestId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PointOfInterest>> GetPointsOfInterestsForACity(int cityId)
        {
            return await _context.PointOfInterests.Where(c => c.CityId == cityId).ToListAsync();
        }

        public async Task<bool> IsCityExisted(int cityId)
        {
            return await _context.Cities.AnyAsync(c => c.Id == cityId);

        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() >= 0);
        }
    }
}
