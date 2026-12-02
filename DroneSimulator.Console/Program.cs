using System.Net.Http.Json;




static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }

 var droneI = new DroneModel("The Drone", 4, 1000);
 var droneII = new DroneModel("Drone", 3, 500);
 Console.WriteLine(droneI);
 Console.WriteLine(droneII);

{
    //routeOut henter ut informasjonen sin fra RouteInfo, 
    var routeOut = await DroneDashClient().GetFromJsonAsync<RouteInfo> ("api/routeinfo"); // legger http kallet til en variabel? 

    if(routeOut is not null)//sjekker om routeOut ikke er null 
    {
        Console.WriteLine($"{droneI.Name} on route");

       foreach(var checkpoint in routeOut.Checkpoints)
        {
            Console.WriteLine("Drone nearing checkpoint");
            await Task.Delay(droneI.DelayMs);
            Console.WriteLine($"Drone reached {checkpoint}");
        }
       
       /* Console.WriteLine(routeOut.DroneName);
        Console.WriteLine(string.Join(", ", routeOut.Checkpoints));
        Console.WriteLine(routeOut.Weather.Condition);
        Console.WriteLine(routeOut.Weather.WindEffect);
        Console.WriteLine(routeOut.Restrictions.IsRestricted);
        Console.WriteLine(routeOut.Restrictions.ExtraDelayMS);*/
    }
}

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);//RouteInfo innholder WheaterInfo og RestrictionsInfo
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);