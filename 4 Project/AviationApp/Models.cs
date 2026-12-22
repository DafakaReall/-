namespace AviationApp;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Airport> Airports { get; set; } = new();
}

public class Airport
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IataCode { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public List<Aircraft> Aircrafts { get; set; } = new();
}

public class Aircraft
{
    public int Id { get; set; }
    public string TailNumber { get; set; } = string.Empty;
    public int AirportId { get; set; }
    public Airport Airport { get; set; } = null!;
    public AircraftSpecs? Specs { get; set; }
}

public class AircraftSpecs
{
    public int Id { get; set; }
    public string Model { get; set; } = string.Empty;
    public int PassengerCapacity { get; set; }
    public int RangeKm { get; set; }
    public int AircraftId { get; set; }
    public Aircraft Aircraft { get; set; } = null!;
}