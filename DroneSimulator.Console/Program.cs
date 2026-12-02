using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;




static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }
 List<DroneModel> droneGarage = new List<DroneModel>();
 {
        droneGarage.Add(new DroneModel("Alpha", 4, 1500));
        droneGarage.Add(new DroneModel("Beta", 6, 2500));
        droneGarage.Add(new DroneModel("Charlie", 3, 5000));
}

{
    //routeOut henter ut informasjonen sin fra RouteInfo, 
    var routeOut = await DroneDashClient().GetFromJsonAsync<RouteInfo> ("api/routeinfo");

    if(routeOut is not null) 
    {
        Console.WriteLine("## DRONES ARE WAITING ##");

        foreach(DroneModel drone in droneGarage)
        {
            Console.WriteLine($"{drone.Name} prepearing for fligth");
            await Task.Delay(drone.DelayMs);
            foreach(var checkpoint in routeOut.Checkpoints.Take(drone.MaxCheckPoints))
                {   
                     Console.WriteLine("Drone nearing checkpoint");

                    await Task.Delay(drone.DelayMs);
                    Console.WriteLine($"Drone reached {checkpoint}");
                    await Task.Delay(drone.DelayMs);

                }// dronene skal kunne kjøre samtidig, dronene skal hente data fra værAPIen og få delayMS basert på data derfra 
        }

    }
    static async Task FlyDroneAsync(DroneModel drone, RouteInfo route)
    {
        Console.WriteLine($"{drone.Name} prepearing for fligth");
        await Task.Delay(drone.DelayMs);
        foreach(var checkpoint in routeOut.Checkpoints.Take(drone.MaxCheckPoints))
            {   
                Console.WriteLine("Drone nearing checkpoint");
                await Task.Delay(drone.DelayMs);
                Console.WriteLine($"Drone reached {checkpoint}");
                await Task.Delay(drone.DelayMs);

            }   
    }
}

record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);//RouteInfo innholder WheaterInfo og RestrictionsInfo
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);