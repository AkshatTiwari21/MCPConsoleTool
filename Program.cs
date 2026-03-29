using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using MCPConsoleTool;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Services
    .AddSingleton<CarService>()
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();

[McpServerToolType]
public class CarTool
{
    private readonly CarService carService;

    public CarTool(CarService carService)
    {
        this.carService = carService;
    }

    [McpServerTool, Description("Get a list of cars.")]
    public async Task<string> GetCars()
    {
        var cars = await carService.GetCars();
        return JsonSerializer.Serialize(cars, CarContext.Default.ListCar);
    }

    [McpServerTool, Description("Get a car by name.")]
    public async Task<string> GetCar([Description("The name of the car to get details for")] string name)
    {
        var car = await carService.GetCar(name);
        return JsonSerializer.Serialize(car, CarContext.Default.Car);
    }
}