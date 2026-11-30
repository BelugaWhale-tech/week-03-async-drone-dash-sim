var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var weatherConditions = new[]
{
    "Frysende", "Stiv kuling", "Kjølig", "Mildt", "Varmt", "Lummert", "Regn", "Snø",
};


app.MapGet("api/routeinfo", (string droneName, List<string> checkpoints) =>
{
    var random = new Random();
    var weather = new WeatherInfo(
        Condition: weatherConditions[random.Next(weatherConditions.Length)],
        WindEffect: random.Next(0, 2) == 0 ? "Motvind" : "Medvind"
    );

    var restrictions = new RestrictionsInfo(
        IsRestricted: random.Next(0, 2) == 0,
        ExtraDelayMS: random.Next(100, 1000)
    );

    return new RouteInfo(droneName, checkpoints, weather, restrictions);
});

app.Run();

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);