internal class Solution
{
    private static void Main(string[] args)
    {
        try
        {
            int smallSpots = ReadInt("How many small spots?");
            int regularSpots = ReadInt("How many regular spots?");
            int largeSpots = ReadInt("How many large spots?");

            var parkingLot = new ParkingLot(smallSpots, regularSpots, largeSpots);

            Console.WriteLine($"Total spots: {parkingLot.TotalSpots}");
            Console.WriteLine($"Empty? {parkingLot.IsEmpty}");
            Console.WriteLine();

            parkingLot.ParkVehicle(new Motorcycle());
            parkingLot.ParkVehicle(new Car());
            parkingLot.ParkVehicle(new Van());

            Console.WriteLine($"Remaining spots: {parkingLot.RemainingSpots.Count}");
            Console.WriteLine($"Small full? {parkingLot.SpotsBySizeIsFull(SpotSize.Small)}");
            Console.WriteLine($"Regular full? {parkingLot.SpotsBySizeIsFull(SpotSize.Regular)}");
            Console.WriteLine($"Large full? {parkingLot.SpotsBySizeIsFull(SpotSize.Large)}");
            Console.WriteLine($"Full? {parkingLot.IsFull}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.WriteLine(message);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter a valid non-negative integer.\n");
        }
    }
}

internal class ParkingLot
{
    private readonly List<ParkingSpot> Spots = [];

    internal ParkingLot(int small, int regular, int large)
    {
        Spots.AddRange(CreateSpots(SpotSize.Small, small));
        Spots.AddRange(CreateSpots(SpotSize.Regular, regular));
        Spots.AddRange(CreateSpots(SpotSize.Large, large));
    }

    internal int TotalSpots => Spots.Count;
    internal bool IsFull => Spots.All(it => it.IsOccupied);
    internal bool IsEmpty => Spots.All(it => !it.IsOccupied);

    internal bool SpotsBySizeIsFull(SpotSize spotSize) => Spots.Where(s => s.Size == spotSize).All(s => s.IsOccupied);

    internal List<ParkingSpot> RemainingSpots => Spots.Where(it => !it.IsOccupied).ToList();

    internal void ParkVehicle(Vehicle vehicle)
    {
        try
        {
            var availableSpots = Spots.Where(s => !s.IsOccupied).ToList();

            var chosenSpots = FindSuitableSpots(vehicle, availableSpots) ?? throw new UnavailableSpotsException(vehicle.Type);

            foreach (var spot in chosenSpots)
                spot.ParkVehicle(vehicle);
        }
        catch (UnavailableSpotsException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static List<ParkingSpot>? FindSuitableSpots(Vehicle vehicle, List<ParkingSpot> availableSpots)
    {
        foreach (var rule in vehicle.RequiredSpotsToParkBySize)
        {
            var spotSize = rule.Key;
            var needed = rule.Value;

            var compatibleSpots = availableSpots
                // Enum comparison is a direct integer comparison not string comparison
                .Where(s => s.Size == spotSize)
                .Take(needed)
                .ToList();

            if (compatibleSpots.Count == needed)
                return compatibleSpots;
        }

        return null;
    }

    private static IEnumerable<ParkingSpot> CreateSpots(SpotSize size, int quantity)
    {
        for (int i = 0; i < quantity; i++)
            yield return new ParkingSpot(size);
    }
}

internal class ParkingSpot
{
    internal ParkingSpot(SpotSize size)
    {
        Size = size;
    }

    internal SpotSize Size { get; }
    internal bool IsOccupied { get; private set; }
    internal Vehicle? Vehicle { get; private set; }

    internal void ParkVehicle(Vehicle vehicle)
    {
        if (IsOccupied)
            throw new SpotOccupiedException();

        Vehicle = vehicle;
        IsOccupied = true;
    }
}

internal abstract class Vehicle
{
    internal abstract VehicleType Type { get; }

    internal abstract Dictionary<SpotSize, int> RequiredSpotsToParkBySize { get; }
}

internal class Motorcycle : Vehicle
{
    internal override VehicleType Type => VehicleType.Motorcycle;

    internal override Dictionary<SpotSize, int> RequiredSpotsToParkBySize => new()
    {
        { SpotSize.Small, 1 },
        { SpotSize.Regular, 1 },
        { SpotSize.Large, 1 }
    };
}

internal class Car : Vehicle
{
    internal override VehicleType Type => VehicleType.Car;

    internal override Dictionary<SpotSize, int> RequiredSpotsToParkBySize => new()
    {
        { SpotSize.Regular, 1 },
        { SpotSize.Large, 1 }
    };
}

internal class Van : Vehicle
{
    internal override VehicleType Type => VehicleType.Van;

    internal override Dictionary<SpotSize, int> RequiredSpotsToParkBySize => new()
    {
        { SpotSize.Large, 1 },
        { SpotSize.Regular, 3 }
    };
}

internal enum VehicleType
{
    Motorcycle,
    Car,
    Van
}

internal enum SpotSize
{
    Small,
    Regular,
    Large
}

internal class SpotOccupiedException : Exception
{
    public SpotOccupiedException() : base("Spot is alredy occupied")
    {
    }
}

internal class UnavailableSpotsException : Exception
{
    public UnavailableSpotsException(VehicleType vehicleType) : base($"There is no spots to park {vehicleType}")
    {
    }
}