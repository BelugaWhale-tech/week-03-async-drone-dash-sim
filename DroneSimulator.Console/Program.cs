using System.Net.Http.Json;




static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }

 var droneI = new DroneModel("The Drone", 4, 400);
 Console.WriteLine(droneI);

{
    //routeOut henter ut informasjonen sin fra RouteInfo, 
    var routeOut = await DroneDashClient().GetFromJsonAsync<RouteInfo> ("api/routeinfo"); // legger http kallet til en variabel? 

    if(routeOut is not null)//sjekker om routeOut ikke er null 
    {
        Console.WriteLine(routeOut.DroneName);
        Console.WriteLine(string.Join(", ", routeOut.Checkpoints));
        Console.WriteLine(routeOut.Weather.Condition);
        Console.WriteLine(routeOut.Weather.WindEffect);
        Console.WriteLine(routeOut.Restrictions.IsRestricted);
        Console.WriteLine(routeOut.Restrictions.ExtraDelayMS);
    }
}

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);//RouteInfo innholder WheaterInfo og RestrictionsInfo
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);