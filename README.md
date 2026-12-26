<p align="center">
  <img src="docs/images/banner.png" alt="Meadow.Horizon: Die Daten aus Lely Horizon, lesbar für Meadow und Claude" width="100%">
</p>

<p align="center">
  <a href="https://github.com/BenjaminBiber/Meadow.Horizon/releases/latest"><img src="https://img.shields.io/github/v/release/BenjaminBiber/Meadow.Horizon?label=Version&color=3F7D6C" alt="Neueste Version"></a>
  <a href="https://github.com/BenjaminBiber/Meadow.Horizon/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/BenjaminBiber/Meadow.Horizon/build.yml?branch=main&label=Build" alt="Build-Status"></a>
  <img src="https://img.shields.io/badge/Windows-x64-0B2E3C" alt="Windows x64">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/MCP-61_Werkzeuge-0B2E3C?logo=modelcontextprotocol&logoColor=white" alt="MCP mit 61 Werkzeugen">
  <img src="https://img.shields.io/badge/Datenbank-nur_lesend-3F7D6C" alt="Datenbank: nur lesend">
</p>

<p align="center">
  <a href="https://github.com/BenjaminBiber/Meadow.Horizon/releases/latest"><b>Herunterladen</b></a> ·
  <a href="#einrichten">Einrichten</a> ·
  <a href="#meadow-anbinden">Meadow</a> ·
  <a href="#claude-anbinden">Claude</a> ·
  <a href="#api">API</a> ·
  <a href="#sicherheit">Sicherheit</a>
</p>

Kleines Windows-Programm für den PC, auf dem **Lely Horizon** läuft. Es sitzt als Symbol neben der Uhr und stellt
die Daten aus der Horizon-Datenbank **nur lesend** bereit:

- als **REST-API**, aus der [Meadow](https://github.com/BenjaminBiber/4Cows) den Tierbestand holt,
- als **MCP-Server**, über den Claude Fragen zur Herde und zu den Robotern beantwortet.

Eine einzige EXE, keine Installation, kein .NET nötig.

<p align="center">
  <img src="docs/images/ablauf.svg" alt="Meadow.Horizon liest auf dem Horizon-PC die Datenbank. Meadow holt den Tierbestand über REST, Claude fragt über MCP." width="860">
</p>

## Einrichten

1. `Meadow.Horizon.exe` aus dem [neuesten Release](https://github.com/BenjaminBiber/Meadow.Horizon/releases/latest)
   laden und in einen festen Ordner legen, in dem der angemeldete Benutzer schreiben darf (etwa `C:\Meadow.Horizon`).
   Das Programm trägt sich mit diesem Pfad in den Autostart ein und tauscht sich dort bei Updates selbst aus.
2. Starten. Die EXE ist nicht signiert, deshalb warnt Windows beim ersten Mal: *Weitere Informationen → Trotzdem ausführen*.
3. Im Fenster auf **Verbindung testen** klicken. Voreingestellt ist die übliche Horizon-Instanz auf demselben PC
   (`.\T4C3`, Datenbank `Lely`) mit Windows-Anmeldung.
4. Läuft Meadow auf einem anderen Rechner: **Im lokalen Netz freigeben** anhaken und speichern. Dabei fragt Windows
   einmal nach Administratorrechten, um den Port in der Firewall zu öffnen, und zwar nur für das eigene Netz.

> [!NOTE]
> Das Programm startet mit der Windows-Anmeldung. Ist niemand angemeldet, läuft es nicht.

| Punkt am Symbol | Bedeutung |
| --- | --- |
| 🟢 grün | API und Verbindung zu Horizon stehen. |
| 🔴 rot | Eins von beiden steht nicht. Der Grund steht im Fenster. |
| ⚪ grau | Das Programm startet gerade. |

<p align="center">
  <img src="docs/images/fenster.png" alt="Das Fenster von Meadow.Horizon mit dem Reiter Einstellungen" width="560">
</p>

## Meadow anbinden

Im Fenster auf **Meadow-Einstellungen kopieren** klicken und die zwei Zeilen in die `.env` neben Meadows
`docker-compose.yml` einfügen:

```
HORIZON_URL=http://<adresse-des-horizon-pcs>:5760
HORIZON_KEY=<schlüssel>
```

Danach Meadow mit `docker compose up -d` neu starten. Der Horizon-PC sollte im Router eine feste Adresse haben.

## Claude anbinden

Im Fenster oder im Tray-Menü auf **MCP-Befehl kopieren** klicken und den Befehl im Terminal ausführen. Er sieht so aus:

```
claude mcp add --transport http horizon http://localhost:5760/mcp --header "Authorization: Bearer <schlüssel>"
```

Von einem anderen Rechner im Netz geht es genauso, sobald die Freigabe eingeschaltet ist.

Danach kannst du zum Beispiel fragen:

- *Welche Kühe brauchen heute Aufmerksamkeit, und warum?*
- *Wie hat sich die Milch von Kuh 142 in den letzten 30 Tagen entwickelt?*
- *Welcher Roboter hatte diese Woche die meisten Fehlmelkungen?*
- *Wer kalbt in den nächsten drei Wochen, und wer muss vorher trockengestellt werden?*
- *Was hat das Kraftfutter je Kilogramm Milch letzten Monat gekostet?*

Es gibt 61 feste Werkzeuge, etwa `find_animals`, `get_animal`, `get_attention_list`, `get_milkings` oder
`get_robot_performance`. Freies SQL gibt es bewusst nicht.

## API

Alle Aufrufe sind `GET` und brauchen den Schlüssel als `Authorization: Bearer <schlüssel>` oder `X-Api-Key: <schlüssel>`.
Die vollständige Beschreibung liegt unter `/openapi/v1.json`.

Die Datenpfade beginnen alle mit `/api/v1`:

| Bereich | Pfade | Felder |
| --- | --- | ---: |
| **Tiere**, auch abgegangene | `/animals` · `/animals/{id}` · `/animals/{id}/overview` · `/groups` · `/locations` · `/transfers` · `/animals/current` · `/animals/location-history` · `/animals/scores` · `/animals/reminders` · `/animals/notes` · `/animals/settings` | 139 |
| **Herde** und Horizon selbst | `/herd/daily` · `/herd/locations` · `/herd/kpis` · `/herd/tasks` · `/system` | 78 |
| **Milch**, je Tag, je Melkung und je Viertel | `/milk/daily` · `/milk/visits` · `/milk/quarters` · `/milk/official` · `/milk/separations` | 132 |
| **Reproduktion** | `/reproduction/lactations` · `/reproduction/inseminations` · `/reproduction/pregnancies` · `/reproduction/heats` · `/reproduction/current` · `/reproduction/pregnancy-rate` · `/reproduction/sires` | 124 |
| **Gesundheit** | `/health/attention` · `/health/activity` · `/health/daily` · `/health/risk` · `/health/diagnoses` · `/health/medications` · `/health/udder` · `/health/rumination` · `/health/rolling` · `/health/treatments` · `/health/medicines` · `/health/diseases` · `/health/treatment-plans` · `/health/incidence` | 206 |
| **Fütterung** | `/feeding/daily` · `/feeding/visits` · `/feeding/feeds` · `/feeding/prices` · `/feeding/table` · `/feeding/targets` · `/feeding/locations` · `/feeding/advice` | 91 |
| **Roboter** und Tankmilch | `/robots` · `/robots/performance` · `/robots/visits` · `/robots/messages` · `/robots/tank` · `/robots/routing` · `/robots/downtimes` · `/robots/running-hours` · `/robots/sensor-changes` · `/robots/calibrations` · `/robots/unknown-tags` | 171 |

Dazu kommen `/api/v1/status`, das die Verbindung zu Horizon prüft, und `/api/health` als einziger Pfad ohne Schlüssel.

- `from` und `to` sind Tage (`2026-03-15`) und zählen beide mit. Zeiten sind Ortszeit des Hofs.
- Große Tabellen liefern ohne Zeitraum die letzten sieben Tage. Höchstens gehen 31 Tage für die ganze Herde und
  366 Tage für ein einzelnes Tier. Listen mit wenigen Zeilen je Tag (`/herd/…`, `/robots/performance`,
  `/robots/running-hours`, `/feeding/locations`, `/milk/official`) gehen immer bis 366 Tage; die Milchleistungsprüfung
  liefert ohne Zeitraum die letzten 90.
- `/animals/current`, `/animals/settings`, `/reproduction/current` und `/feeding/targets` zeigen den Stand von jetzt und
  kennen keinen Zeitraum.
- Steht bei Zeiten und Mengen keine Einheit im Feldnamen, ist sie in Horizon nicht dokumentiert. Der Wert kommt dann
  unverändert.
- `limit` (Vorgabe 500, höchstens 5000) und `offset` blättern. `hasMore: true` heißt, es fehlen noch Zeilen.
- Fehler kommen als `application/problem+json`: `400` Anfrage unsinnig, `401` Schlüssel falsch, `404` Tier unbekannt,
  `503` Horizon gerade nicht lesbar.

## Sicherheit

- **Nur lesen.** Jede Verbindung wechselt als Erstes und unwiderruflich auf den Datenbankbenutzer `BenchmarkReadOnly`,
  den Horizon selbst mitbringt, und prüft das. Klappt der Wechsel nicht, wird nichts gelesen. Ein Test belegt, dass auf
  diesem Weg nicht einmal ein Administrator schreiben könnte.
- **Horizon hat Vorrang.** Höchstens zwei Abfragen gleichzeitig, je ein Prozessorkern, kurze Wartezeit bei Sperren. Bei
  einem Konflikt gibt immer dieses Programm nach.
- **Zu bis zur Freigabe.** Ohne den Haken lauscht die API nur auf dem eigenen PC.
- **Ein Schlüssel für alles.** Er entsteht beim ersten Start und liegt in `%LOCALAPPDATA%\Meadow.Horizon\settings.json`.
- **Keine Zugangsdaten.** Benutzer, Tokens und Gerätezugänge aus Horizon werden nie gelesen.
- **Wenig Persönliches.** Von Kontakten (etwa Tierarzt oder Besamer) geht nur der Name hinaus. Notizen ohne Bezug zu
  einem Tier bleiben verborgen.

> [!WARNING]
> Im Netz wandert der Schlüssel unverschlüsselt (HTTP). Das Programm gehört deshalb ins eigene Netz und nie per
> Portfreigabe ins Internet.

## Updates

Das Programm sieht beim Start und alle zwölf Stunden bei GitHub nach. Installiert wird nur auf Klick: Es lädt die neue
EXE, vergleicht die Prüfsumme, tauscht sich aus und startet neu. Startet die neue Version nicht, kommt die alte zurück.
Ohne Internet läuft alles andere normal weiter.

## Umstieg vom alten Horizon-Agent

<details>
<summary>Schritte anzeigen</summary>

Früher gab es im Meadow-Repo einen Windows-Dienst, der die Daten an Meadow geschickt hat. Reihenfolge ohne Lücke:

1. In Meadows `.env` vorübergehend `COW_SYNC_SOURCE=XLink` setzen und neu starten. Dann kommt der Bestand über XLink.
2. Den alten Dienst auf dem Horizon-PC mit seinem `uninstall.ps1` entfernen.
3. Meadow.Horizon einrichten wie oben, Meadow aktualisieren und `HORIZON_URL` und `HORIZON_KEY` eintragen.
4. `COW_SYNC_SOURCE` wieder entfernen und Meadow neu starten.

</details>

## Entwickeln

Gebaut wird mit dem .NET-10-SDK, auch auf macOS und Linux. Starten lässt sich die EXE nur unter Windows.

```
dotnet run --project tests/Meadow.Horizon.Tests
dotnet publish src/Meadow.Horizon.App -c Release -o publish
```

Die SQL-Tests laufen, wenn `HORIZON_TEST_SQL` auf einen **Wegwerf-SQL-Server** zeigt, sonst werden sie übersprungen. Sie
legen dort eigene Datenbanken an und löschen sie wieder.

| Ordner | Inhalt |
| --- | --- |
| `src/Meadow.Horizon.Core` | Abfragen, API, MCP, Update-Logik |
| `src/Meadow.Horizon.App` | Tray-Symbol und Fenster |
| `tests/Meadow.Horizon.Tests` | Tests, darunter ein Nachbau der benutzten Horizon-Tabellen |

Jeder Push wird gebaut und getestet. Ein Release entsteht in GitHub unter *Actions → Release → Run workflow* mit der
Auswahl patch, minor oder major.

## Lizenz

Proprietär, siehe [LICENSE](LICENSE). Lely, Horizon und Astronaut sind Marken von Lely. Dieses Projekt steht in keiner
Verbindung zu Lely.
