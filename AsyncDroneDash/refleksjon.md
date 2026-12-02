# Refleksjon

## Del A

Uten Join går hovedprogrammet videre med en gang, selv om dronene fortsatt flyr.

## Thread/Join og async/await

Med Thread starter jeg egne tråder og bruker Join for å vente på dem. Det gir kontroll, men trådene bruker ressurser mens de venter. I dette eksempelet stopper Thread.Sleep tråden. Med async/await, for eksempel Task.Delay, trenger ikke en tråd å stå og vente hele tiden. Async-kode er også lettere å lese når jeg skal vente på flere ting, men feilene må fortsatt håndteres.

## Feil i Del A og Del B

I Del A er det ikke noe try/catch rundt drone-trådene. Hvis en exception ikke blir håndtert i en Thread, kan hele programmet krasje.

I Del B blir feilen lagret i Task-en. Når jeg awaiter Task.WhenAll, kommer feilen videre til catch-blokken. Der skriver programmet ut en feilmelding. WhenAll venter på at alle dronene er ferdige, også hvis en av dem får en feil.

## Del C

Det som er litt utfordrende er å hente vær og ruter samtidig, og så vente til alle svarene har kommet før dronene starter. Jeg løser det med Task.WhenAll. Jeg har også satt timeout til 2,5 sekunder. Hvis det tar for lang tid, kommer en timeout-melding, og hvis det er nettverksfeil, får jeg en egen feilmelding.

## Når kan blokkering bli et problem?

1. Hvis et brukergrensesnitt venter på .Result eller .Wait(), kan hele vinduet fryse mens det venter på svar.
2. På en server kan mange blokkerte tråder gjøre at nye forespørsler må vente lenge. .Result kan også føre til deadlock i noen tilfeller.
