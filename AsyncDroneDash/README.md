# Async Drone Dash

## Starte programmet

Åpne en terminal i `AsyncDroneDash`-mappen og start appen:

```bash
dotnet run --project DroneDash.App/DroneDash.App.csproj
```

Appen viser en meny. Skriv inn tallet for delen du vil kjøre:

| Valg | Hva det gjør                                     |
| ---- | ------------------------------------------------ |
| `1`  | Kjører Del A med egne tråder og `Join`.          |
| `2`  | Kjører Del B med async/await uten simulert feil. |
| `3`  | Kjører Del B og simulerer en motorfeil.          |
| `4`  | Kjører Del C og henter data fra kontrolltårnet.  |
| `0`  | Avslutter appen.                                 |

## Kjøre Del C

Del C trenger at kontrolltårnet kjører samtidig. Åpne en ekstra terminal i `AsyncDroneDash`-mappen og start serveren:

```bash
dotnet run --project DroneDash.ControlTower/DroneDash.ControlTower.csproj
```

La serveren kjøre, og start appen i den første terminalen. Velg deretter `4`. Kontrolltårnet lytter på `http://localhost:5050`. Hvis serveren ikke kjører, eller ikke svarer innen 2,5 sekunder, viser appen en feilmelding.
