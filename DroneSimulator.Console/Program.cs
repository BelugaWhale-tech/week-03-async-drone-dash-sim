static HttpClient DroneDashClient()
 {
     var httpClient = new HttpClient();
     httpClient.BaseAddress = new Uri("http://localhost:5142");
     return httpClient;
 }

{
    
    var routeOut = await DroneDashClient().GetStringAsync("api/routeinfo");
    Console.WriteLine(routeOut);
}