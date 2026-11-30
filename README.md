## C# intermediate uke 3 oppgave. Drone dash simulator ## 
Bygg en simulator der flere "LeveringsDroner" flyr ruter, henter data fra en kontrolltårn tjeneste og rapporterer fremdrift. Her er poenget å erfare forskjellen mellom:
* Thread + Join (manuell trådhåndtering)
* async/ await + Task.Whenall(moderne synkronitet)
og å konsumere en ekstern eller selvhosted HTTP- tjeneste asynkront med HTTPClient.
##                  ##
## Setting##
Vi bygger en "Async Drone Dash" Simulator.
* hver drone har navn, antall "checkpoints" og en forinkelse(ms delay) per steg.
* Ett kontrolltårn- API som leverer ruteinfo, vær og midlertidige restriksjoner(som kan påvirke forsinkelser eller gi feil)
## FellesModell## 
DroneModel: Name(string), MaxCheckPoints(int), DelayMS(int)
