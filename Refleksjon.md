## C# intermediate uke 3 oppgave. Drone dash simulator ## 
Bygg en simulator der flere "LeveringsDroner" flyr ruter, henter data fra en kontrolltårn tjeneste og rapporterer fremdrift. Her er poenget å erfare forskjellen mellom:
* Thread + Join (manuell trådhåndtering)
* async/ await + Task.Whenall(moderne synkronitet)
og å konsumere en ekstern eller selvhosted HTTP- tjeneste asynkront med HTTPClient.

## Tanker ##
Jo mer kode som kommer jo vanskeligere blir det å holde oversikt? 
Jeg burde delt prosjektet opp i sikkelig mappestruktur mest for min egen del. kanskje ikke nødvendig mtp størrelsen, men jeg hadde nok hatt nytte av det.

## Setting ##
Vi bygger en "Async Drone Dash" Simulator.
* hver drone har navn, antall "checkpoints" og en forinkelse(ms delay) per steg.
* Ett kontrolltårn- API som leverer ruteinfo, vær og midlertidige restriksjoner(som kan påvirke forsinkelser eller gi feil)

## FellesModell ## 
DroneModel: Name(string), MaxCheckPoints(int), DelayMS(int)

## ##
jaok så vi har ikke lest hele oppgaveteksten. lese over igjen, finne ut om vi faktisk har bygget prosjektet etter oppgaven.

## ArbeidsFlyt?##
Har startet på selve prosjektet, laget consoleapp for å håndtere kjøring av programmet, og en webapi for å håndtere HTTP requests. 
Har lagt til en class for DroneModel. 
Mye gjort, klart å hente fra API til konsollen, får skriv ut informasjonen fra dronen, det er da hele JSON teksten, jobbber mot å gjøre JSON om til ett objekt. Planen er å lage C# typer i console-appen som speiler JSON strukturen. 

##
Skal vi lage en shared prosjekt eller beholde det som det står nå? vurderingssak, ikke nødvendig i forhold til oppgaveteksten?
Aldri lært om .shared heller, best å la det ligge. 
dotnet new classlib -n DroneSimulator.Shared
dotnet sln week-03-async-drone-dash-sim.sln add DroneSimulator.Shared/DroneSimulator.Shared.csproj
dotnet add DroneSimulator.Console/DroneSimulator.Console.csproj reference DroneSimulator.Shared/DroneSimulator.Shared.csproj
##

Gjelder dronegarage og checkpoint:
alle dronene skal starte sammtidig, fiks så alle får lik oppstart men fullfører separat basert på checkpoitns og msDelay
Mangler delayMS fra weatherAPI, forsinkelser må regnes ut. 
delay() og .waits brukes der det gir mening

trenger melding for når dronene har nådd siste mål, skriv it navn på droner og annen data for turen.

føler jeg har steady progress. nå kjører dronene async uavhengig av hverandre, dataen fra turen blir lagret og kan skrives ut til terminal, den henter vær verdier fra API.

## neste steg ##
neste steg for oppgaven er thread + join. lage en separat sammenligning der droner kjører med tårder og Join, og se hvordan det skiller seg fra async/await+ Task.WhenAlls


opprett ny metode for å kjøre droner med thread+join, bruk sleep som venting, i egen blokk, opprett en thread per drone, start dem alle og lagre trådene i en liste, etter at alle er startet, gå gjennom lista og kall join() på hver tråd, når alle join() kallene er ferdig skal jeg skrive "alle dronene er ferdig" 
vi kjører async og thread+join() metoden med samme rute.