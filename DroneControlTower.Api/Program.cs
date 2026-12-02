var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var weatherConditions = new[]
{
    "Frysende", "Kjølig", "Mildt", "Varmt", "Lummert", "Regn", "Snø",
};


app.MapGet("api/routeinfo", () =>
{
    var random = new Random();
    var weather = new WeatherInfo(
        Condition: weatherConditions[random.Next(weatherConditions.Length)],
        WindEffect: random.Next(0, 2) == 0 ? "Medvind" : "Motvind"
    );

    var isRestricted = random.Next(0, 2) == 0;
    var extraDelayMS = 0;
    
    if(isRestricted)
    {
        extraDelayMS = random.Next(100, 1001);
    }

    var restrictions = new RestrictionsInfo(isRestricted, extraDelayMS);

    return new RouteInfo(DroneName: "Drone 1", Checkpoints: new List<string> { "Checkpoint 1", "Checkpoint 2", "Checkpoint 3", "Checkpoint 4", "Checkpoint 5", "Checkpoint 6" }, Weather: weather, Restrictions: restrictions);
});

app.Run();

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);