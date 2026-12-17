# GameFlow — assessmentprototype


## Wat zit erin?
De frontend gebruikt HTML, CSS en JavaScript en bevat:
- Startscenario's voor vier teams
- Doelen kiezen (precies drie) en strategie selecteren
- Event, drie voorbeeld-KPI's en een actie kiezen
- Spellenronde met score, hint, leaderboard en teampositie
- Resultaatscherm, reflectienotitie en navigatie door vier demo-rondes
- Settings met een hoog-contrastoptie

## Belangrijke afbakening
Dit is een front-enddemonstratie, geen volledige GameFlow-game. De getoonde scenario's, KPI's, hints, scores en puntentoekenning zijn voorbeeldgegevens. De officiële spelregels en teksten moeten met de projectrequirements worden gevalideerd. Er is geen backend, database, login of permanente opslag.

## Backend Identity bootstrap
De backend kan de eerste Admin-account eenmalig aanmaken met configuratie. Gebruik lokaal .NET User Secrets (vul zelf een gebruikersnaam en sterk wachtwoord in):

```powershell
dotnet user-secrets set "AdminBootstrap:Gebruikersnaam" "<gebruikersnaam>" --project backend\backend.csproj
dotnet user-secrets set "AdminBootstrap:Wachtwoord" "<sterk-wachtwoord>" --project backend\backend.csproj
```

Na de eerste succesvolle start kan deze bootstrapconfiguratie worden verwijderd. De aangemaakte Admin blijft in de database bestaan. Nieuwe Team-accounts kunnen alleen Team worden; een Admin kan een bestaande gebruiker via `POST /admin/users/{userName}/spelleider` de rol Spelleider geven. De gebruiker moet opnieuw inloggen voordat de nieuwe rol in de Identity-cookie beschikbaar is.

## Korte uitleg voor assessment
Ik heb een zelfstandig front-endprototype gemaakt met HTML voor de structuur, CSS voor de vormgeving en JavaScript voor navigatie en interacties. De gebruiker kan door scenario's, doelen, events, de spellenronde en resultaten navigeren. Voor de demonstratie gebruik ik voorbeeldgegevens. De officiële spelregels en scoreberekening moeten nog worden gevalideerd met de requirements."

## Database
Voor de database van ons project gebruiken we SQL Server. In de database voegen we de rollen 'Team', 'Spelleider' en 'Admin' toe voor onze simulatie. 
'Team' heeft deze functies:
-Inloggen en uitloggen, eigen account/rollen bekijken via /me.
-Een teamaccount aan één team koppelen.
-Hij mag spellen en supermarkten bekijken.
-Het spel spelen: de teams selecteren hun doelen, strategieën en beslissingen om zoveel punten te scoren door het goed beheren van hun supermarkt.

'Spelleider' heeft de volgende functies:
-Dezelfde functies als 'Team'.
-Spellen en supermarkten aanmaken.
-Per spel het maximumaantal teams en het maximumaantal deelnemers per team instellen. Een team moet minimaal twee deelnemers kunnen bevatten; de backend bewaakt de ingestelde limieten.

'Admin' heeft de deze functies:
-Dezelfde functies als 'Spelleider'.
-Een gebruiker de rol 'Spelleider' toewijzen.