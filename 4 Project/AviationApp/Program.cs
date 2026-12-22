using AviationApp;

await using var db = new AviationDbContext();
var service = new AviationService(db);
await service.InitAsync();

while (true)
{
    Console.WriteLine("1 - Додати країну | 2 - Додати аеропорт | 3 - Додати літак | 4 - Дані за літаком | 5 - Дані за країною й аеропортом | 0 - Вихід");
    Console.Write("> ");
    var choice = Console.ReadLine()?.Trim();
    if (choice == "0") return;

    switch (choice)
    {
        case "1":
            Console.Write("Назва країни: ");
            var c = await service.AddCountryAsync(Console.ReadLine() ?? "");
            Console.WriteLine($"Додано країну #{c.Id}: {c.Name}");
            break;

        case "2":
            Console.Write("Id країни: ");
            var cid = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Назва аеропорту: ");
            var aname = Console.ReadLine() ?? "";
            Console.Write("IATA код: ");
            var iata = Console.ReadLine() ?? "";
            var ap = await service.AddAirportAsync(cid, aname, iata);
            Console.WriteLine($"Додано аеропорт #{ap.Id}: {ap.Name} ({ap.IataCode})");
            break;

        case "3":
            Console.Write("Id аеропорту: ");
            var aid = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Бортовий номер: ");
            var tail = Console.ReadLine() ?? "";
            Console.Write("Модель: ");
            var model = Console.ReadLine() ?? "";
            Console.Write("Місткість: ");
            var cap = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Дальність (км): ");
            var rng = int.Parse(Console.ReadLine() ?? "0");
            var ac = await service.AddAircraftWithSpecsAsync(aid, tail, model, cap, rng);
            Console.WriteLine($"Додано літак #{ac.Id}: {ac.TailNumber}");
            break;

        case "4":
            Console.Write("Id літака: ");
            var planeId = int.Parse(Console.ReadLine() ?? "0");
            var plane = await service.GetFullByAircraftAsync(planeId);
            if (plane is null) { Console.WriteLine("Не знайдено."); break; }
            Console.WriteLine($"{plane.TailNumber} | {plane.Specs?.Model} ({plane.Specs?.PassengerCapacity} місць, {plane.Specs?.RangeKm} км) | {plane.Airport.Name}, {plane.Airport.Country.Name}");
            break;

        case "5":
            Console.Write("Id країни: ");
            var cId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Id аеропорту: ");
            var aId = int.Parse(Console.ReadLine() ?? "0");
            var country = await service.GetFullByCountryAndAirportAsync(cId, aId);
            var airport = country?.Airports.FirstOrDefault();
            if (airport is null) { Console.WriteLine("Не знайдено."); break; }
            Console.WriteLine($"{country!.Name} -> {airport.Name} ({airport.IataCode})");
            foreach (var p in airport.Aircrafts)
                Console.WriteLine($"  - #{p.Id} {p.TailNumber}: {p.Specs?.Model}");
            break;
    }
}