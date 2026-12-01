using System.Net.Http.Json;




static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }

{
    
    var routeOut = await DroneDashClient().GetFromJsonAsync<RouteInfo> ("api/routeinfo"); // legger http kallet til en variabel? 

    if(routeOut is not null)//sjekker om routeOut ikke er null 
    {
        Console.WriteLine(routeOut.DroneName);
        Console.WriteLine(routeOut.Weather);
        Console.WriteLine(string.Join(",", routeOut.Checkpoints));
    }
}

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);