using Microsoft.EntityFrameworkCore;

namespace AviationApp;

public class AviationService(AviationDbContext db)
{
    public Task InitAsync() => db.Database.EnsureCreatedAsync();

    public Task<List<Country>> GetCountriesAsync() =>
        db.Countries.AsNoTracking().Include(c => c.Airports).OrderBy(c => c.Name).ToListAsync();

    public async Task<Country> AddCountryAsync(string name)
    {
        var country = new Country { Name = name.Trim() };
        db.Countries.Add(country);
        await db.SaveChangesAsync();
        return country;
    }

    public async Task<Airport> AddAirportAsync(int countryId, string name, string iata)
    {
        var airport = new Airport
        {
            CountryId = countryId,
            Name = name.Trim(),
            IataCode = iata.Trim().ToUpperInvariant()
        };
        db.Airports.Add(airport);
        await db.SaveChangesAsync();
        return airport;
    }

    public async Task<Aircraft> AddAircraftWithSpecsAsync(
        int airportId, string tailNumber, string model, int capacity, int rangeKm)
    {
        var aircraft = new Aircraft
        {
            AirportId = airportId,
            TailNumber = tailNumber.Trim().ToUpperInvariant(),
            Specs = new AircraftSpecs
            {
                Model = model.Trim(),
                PassengerCapacity = capacity,
                RangeKm = rangeKm
            }
        };
        db.Aircrafts.Add(aircraft);
        await db.SaveChangesAsync();
        return aircraft;
    }

    public Task<Aircraft?> GetFullByAircraftAsync(int aircraftId) =>
        db.Aircrafts
            .AsNoTracking()
            .Include(a => a.Specs)
            .Include(a => a.Airport)
                .ThenInclude(ap => ap.Country)
            .FirstOrDefaultAsync(a => a.Id == aircraftId);

    public Task<Country?> GetFullByCountryAndAirportAsync(int countryId, int airportId) =>
        db.Countries
            .AsNoTracking()
            .Where(c => c.Id == countryId)
            .Include(c => c.Airports.Where(ap => ap.Id == airportId))
                .ThenInclude(ap => ap.Aircrafts)
                    .ThenInclude(a => a.Specs)
            .FirstOrDefaultAsync();
}