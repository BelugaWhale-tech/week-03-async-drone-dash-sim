## C# intermediate uke 3 oppgave. Drone dash simulator ## 
Bygg en simulator der flere "LeveringsDroner" flyr ruter, henter data fra en kontrolltårn tjeneste og rapporterer fremdrift. Her er poenget å erfare forskjellen mellom:
* Thread + Join (manuell trådhåndtering)
* async/ await + Task.Whenall(moderne synkronitet)
og å konsumere en ekstern eller selvhosted HTTP- tjeneste asynkront med HTTPClient.

## Setting ##
Vi bygger en "Async Drone Dash" Simulator.
* hver drone har navn, antall "checkpoints" og en forinkelse(ms delay) per steg.
* Ett kontrolltårn- API som leverer ruteinfo, vær og midlertidige restriksjoner(som kan påvirke forsinkelser eller gi feil)

## FellesModell ## 
DroneModel: Name(string), MaxCheckPoints(int), DelayMS(int)

## ##

## ArbeidsFlyt?##
Har startet på selve prosjektet, laget consoleapp for å håndtere kjøring av programmet, og en webapi for å håndtere HTTP requests. 
Har lagt til en class for DroneModel. 

##
Skal vi lage en shared prosjekt eller beholde det som det står nå? vurderingssak, ikke nødvendig i forhold til oppgaveteksten?
Aldri lært om .shared heller, best å la det ligge. 
dotnet new classlib -n DroneSimulator.Shared
dotnet sln week-03-async-drone-dash-sim.sln add DroneSimulator.Shared/DroneSimulator.Shared.csproj
dotnet add DroneSimulator.Console/DroneSimulator.Console.csproj reference DroneSimulator.Shared/DroneSimulator.Shared.csproj
##
