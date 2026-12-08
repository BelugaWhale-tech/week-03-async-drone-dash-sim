using System.Diagnostics;
using System.Net.Http.Json;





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
        try
        {
            
            var flights = droneGarage.Select(drone => FlyDroneAsync(drone,routeOut));

        
            var completedFlights =await Task.WhenAll(flights);
        
            foreach(var flightLog in completedFlights)
            {
                Console.WriteLine($"Drone: {flightLog.DroneName}");
                Console.WriteLine($"Vær: {flightLog.Weather.Condition}. {flightLog.Weather.WindEffect} gir {flightLog.Restrictions.ExtraDelayMS} ekstra milisekunder");
                Console.WriteLine($"Reise tid: {flightLog.RecordedFlightTime}");
                Console.WriteLine($"Antall Checkpoints: {flightLog.Checkpoints.Count}");
            }
        }
        catch (InvalidOperationException x)
        {
            Console.WriteLine(x.Message);
        }

        List<Thread> syncGarage = new List<Thread>();
        foreach(var syncDrones in droneGarage)
        {
            var thread = new Thread(() => FlyDroneSync (syncDrones, routeOut));
            thread.Start();
            syncGarage.Add(thread);
        }

        foreach(Thread t in syncGarage) //navngitt "t" for å spare tid lol 
        {
            t.Join();
        }
        Console.WriteLine("All threadDrones completed");
    }


    static async Task<FlightComplete> FlyDroneAsync(DroneModel drone, RouteInfo route)
    {   
        Stopwatch stopWatch = new Stopwatch();

        int calculatedDelay = drone.DelayMs;

        if (route.Restrictions.IsRestricted)
        {
            calculatedDelay = drone.DelayMs + route.Restrictions.ExtraDelayMS; //legger sammen delays til en samlet delay variabel? 
        }
        
        Console.WriteLine($"{drone.Name} prepearing for fligth");
        stopWatch.Start();

        foreach(var checkpoint in route.Checkpoints.Take(drone.MaxCheckPoints))
            {   
                await Task.Delay(calculatedDelay);
                if( checkpoint == "Checkpoint 5")
                {
                    throw new InvalidOperationException("Motorfeil ved checkpoint 5");
                }
                Console.WriteLine($"Drone {drone.Name} reached {checkpoint}");
            }  
        stopWatch.Stop(); 
        TimeSpan timeSpan = stopWatch.Elapsed;
        return new FlightComplete(drone.Name, route.Checkpoints.Take(drone.MaxCheckPoints).ToList(), route.Weather, route.Restrictions, stopWatch.Elapsed);
    }

    static void FlyDroneSync(DroneModel drone, RouteInfo route)
    {
        Stopwatch stopWatch = new Stopwatch();

        int calculatedDelay = drone.DelayMs;

        if (route.Restrictions.IsRestricted)
        {
            calculatedDelay = drone.DelayMs + route.Restrictions.ExtraDelayMS; //legger sammen delays til en samlet delay variabel? 
        }

        Console.WriteLine($"Syncdrone {drone.Name} prepearing for flight");
        stopWatch.Start();

        foreach(var checkpoint in route.Checkpoints.Take(drone.MaxCheckPoints))
        {    
            Thread.Sleep(calculatedDelay);
            Console.WriteLine($"SyncroDrone {drone.Name} reached {checkpoint}");
        }
        Console.WriteLine($"SyncDrone {drone.Name} completed");
        stopWatch.Stop();
        TimeSpan timeSpan = stopWatch.Elapsed;
    }
}  

record FlightComplete(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions, TimeSpan RecordedFlightTime);
record RouteInfo(string DroneName, List<string> Checkpoints, WeatherInfo Weather, RestrictionsInfo Restrictions);//RouteInfo innholder WheaterInfo og RestrictionsInfo
record WeatherInfo(string Condition, string WindEffect);
record RestrictionsInfo(bool IsRestricted, int ExtraDelayMS);