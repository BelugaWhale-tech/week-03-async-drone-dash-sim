using System.Net.Http.Json;
using System.Runtime.CompilerServices;




static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }
 List<DroneModel> droneGarage = new List<DroneModel>
 {
    droneI = new DroneModel("AlphaD", 4, 1000)
    droneII = new DroneModel("BetaD", 3, 2300)
    droneIII = new DroneModel("CharlieD", 6, 4000)
    
 };

 Console.WriteLine(droneI);
 Console.WriteLine(droneII);

{
    //routeOut henter ut informasjonen sin fra RouteInfo, 
    var routeOut = await DroneDashClient().GetFromJsonAsync<RouteInfo> ("api/routeinfo"); // legger http kallet til en variabel? 

    if(routeOut is not null)//sjekker om routeOut ikke er null 
    {
        Console.WriteLine("## DRONES ARE WAITING ##");

        foreach(DroneModel drone in ) 

       foreach(var checkpoint in routeOut.Checkpoints)
        {
            Console.WriteLine("Drone nearing checkpoint");
            await Task.Delay(droneI.DelayMs);
            Console.WriteLine($"Drone reached {checkpoint}");
        }
       // lag en liste med droner
    }
}

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);//RouteInfo innholder WheaterInfo og RestrictionsInfo
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);