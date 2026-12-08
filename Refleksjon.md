## C# intermediate uke 3 oppgave. Drone dash simulator ## 
Bygg en simulator der flere "LeveringsDroner" flyr ruter, henter data fra en kontrolltårn tjeneste og rapporterer fremdrift. Her er poenget å erfare forskjellen mellom:
* Thread + Join (manuell trådhåndtering)
* async/ await + Task.Whenall(moderne synkronitet)
og å konsumere en ekstern eller selvhosted HTTP- tjeneste asynkront med HTTPClient.

## Fjerning av Join ## 
uten join, så skrives "Alle ferdig" rett etter at trådene har startet, trådene fortsetter etterpå. 

## BoilerPlate ##
i denne løsningen opplevde jeg at async kode krevde mindre håndtering rundt dronene. Med Thread måtte jeg opprette og starte hver tråd, lagre dem i en liste og kalle join() for å vente på dem. Med async kunne jeg starte flyturene som tasks og vente på alle med task.WhenAll. det gjorde det enklere å se når alle var ferdig og å håndtere feilen med try/catch. Jeg har ikke nok erfaring ti å si at async altid krever mindre kode, men i dette eksempelet syntes jeg det var lettere og følge.

## Uforutsigbarhet ## 
når flere tråder skriver til kosnollen samtidig kan rekkefølgen på utskriften variere fra kjøring til kjøring, meldinger fra ulike droner kan komme mellom hverandre fordi trådene deler konsoll. Join() venter på at trådene skal bli ferdig men bestemmer ikke rekkefølge på utskriften. 


## Innlagt feil ##
I FlyDroneAsync så la jeg inn en if som sjekker etter checkpoint 5, når det er sant kjører throw new invalidoperationexception(), for å simulere feil(motorstopp i dette tilfellet). 
Task.Whenall venter på at alle droneoppgavene skal bli ferdig, vis en feiler markeres samlingen som feilet. 
await task.whenall ser at oppgaven feiler og sender feilen videre til koden.
catch(invalid..) fanger den opp slik at programmet kan skrive feilmelding istedenfor å avslutte programet og lar oss fortsette kjøringen
Task.whenall venter på alle oppgavene og catch lar programmet fortsette etter try blokken.

## Setting ##
Vi bygger en "Async Drone Dash" Simulator.
* hver drone har navn, antall "checkpoints" og en forinkelse(ms delay) per steg.
* Ett kontrolltårn- API som leverer ruteinfo, vær og midlertidige restriksjoner(som kan påvirke forsinkelser eller gi feil)

## FellesModell ## 
DroneModel: Name(string), MaxCheckPoints(int), DelayMS(int)


## ArbeidsFlyt?##
Har startet på selve prosjektet, laget consoleapp for å håndtere kjøring av programmet, og en webapi for å håndtere HTTP requests. 
Har lagt til en class for DroneModel. 
Mye gjort, klart å hente fra API til konsollen, får skriv ut informasjonen fra dronen, det er da hele JSON teksten, jobbber mot å gjøre JSON om til ett objekt. Planen er å lage C# typer i console-appen som speiler JSON strukturen. 
