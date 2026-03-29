using System.Text.Json;
using System.Text.Json.Serialization;

namespace MCPConsoleTool;

public class CarService
{
    List<Car> carList = new();

    public async Task<List<Car>> GetCars()
    {
        if (carList?.Count > 0)
            return carList;

        try
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "car.json");
            var json = await File.ReadAllTextAsync(filePath);
            carList = JsonSerializer.Deserialize(json, CarContext.Default.ListCar) ?? [];
        }
        catch
        {
            carList = [];
        }

        return carList;
    }

    public async Task<Car?> GetCar(string name)
    {
        var cars = await GetCars();
        return cars.FirstOrDefault(c => c.Name?.Equals(name, StringComparison.OrdinalIgnoreCase) == true);
    }
}

public partial class Car
{
    public string? Name { get; set; }
    public string? Location { get; set; }
    public string? Details { get; set; }
    public string? Image { get; set; }
    public decimal Price { get; set; }
    public int Mileage { get; set; }
    public string? Engine { get; set; }
    public int Horsepower { get; set; }
    public int Torque { get; set; }
    public double ZeroToSixty { get; set; }
    public int TopSpeed { get; set; }
    public int Year { get; set; }
    public string? Transmission { get; set; }
    public double FuelEfficiency { get; set; }
}

[JsonSerializable(typeof(List<Car>))]
[JsonSerializable(typeof(Car))]
internal sealed partial class CarContext : JsonSerializerContext
{

}