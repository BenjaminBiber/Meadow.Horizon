# Meadow.Horizon

Kleines Windows-Programm für den PC, auf dem **Lely Horizon** läuft. Es sitzt als Symbol neben der Uhr und stellt
die Daten aus der Horizon-Datenbank **nur lesend** bereit:

- als **REST-API**, aus der [Meadow](https://github.com/BenjaminBiber/4Cows) den Tierbestand holt,
- als **MCP-Server**, über den Claude Fragen zur Herde und zu den Robotern beantwortet.

Eine einzige EXE, keine Installation, kein .NET nötig.

## Einrichten

1. `Meadow.Horizon.exe` aus dem [neuesten Release](https://github.com/BenjaminBiber/Meadow.Horizon/releases/latest)
   laden und in einen festen Ordner legen, in dem der angemeldete Benutzer schreiben darf (etwa `C:\Meadow.Horizon`).
   Das Programm trägt sich mit diesem Pfad in den Autostart ein und tauscht sich dort bei Updates selbst aus.
2. Starten. Die EXE ist nicht signiert, deshalb warnt Windows beim ersten Mal: *Weitere Informationen → Trotzdem ausführen*.
3. Im Fenster auf **Verbindung testen** klicken. Voreingestellt ist die übliche Horizon-Instanz auf demselben PC
   (`.\T4C3`, Datenbank `Lely`) mit Windows-Anmeldung.
4. Läuft Meadow auf einem anderen Rechner: **Im lokalen Netz freigeben** anhaken und speichern. Dabei fragt Windows
   einmal nach Administratorrechten, um den Port in der Firewall zu öffnen, und zwar nur für das eigene Netz.

Das Programm startet mit der Windows-Anmeldung. Ist niemand angemeldet, läuft es nicht.

Der Punkt am Symbol: **grün** heißt, API und Horizon-Verbindung stehen. **Rot** heißt, eins von beiden nicht; der Grund
steht im Fenster. **Grau** heißt, es startet gerade.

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

Es gibt 23 feste Werkzeuge, etwa `find_animals`, `get_animal`, `get_attention_list`, `get_milkings` oder
`get_robot_performance`. Freies SQL gibt es bewusst nicht.

## API

Alle Aufrufe sind `GET` und brauchen den Schlüssel als `Authorization: Bearer <schlüssel>` oder `X-Api-Key: <schlüssel>`.
Die vollständige Beschreibung liegt unter `/openapi/v1.json`.

| Pfad | Inhalt |
| --- | --- |
| `/api/health` | Läuft die API? Als einziger Pfad ohne Schlüssel. |
| `/api/v1/status` | Prüft die Verbindung zu Horizon. |
| `/api/v1/animals`, `/animals/{id}`, `/animals/{id}/overview` | Tiere, auch abgegangene |
| `/api/v1/groups`, `/locations`, `/transfers` | Gruppen, Standorte, Zu- und Abgänge |
| `/api/v1/milk/daily`, `/milk/visits` | Tagesmilch, einzelne Melkungen |
| `/api/v1/reproduction/lactations`, `/inseminations`, `/pregnancies`, `/heats` | Reproduktion |
| `/api/v1/health/attention`, `/activity`, `/daily`, `/risk`, `/diagnoses`, `/medications` | Gesundheit |
| `/api/v1/feeding/daily` | Kraftfutter |
| `/api/v1/robots`, `/robots/performance`, `/visits`, `/messages`, `/tank` | Roboter und Tankmilch |

- `from` und `to` sind Tage (`2026-03-15`) und zählen beide mit. Zeiten sind Ortszeit des Hofs.
- Große Tabellen liefern ohne Zeitraum die letzten sieben Tage. Höchstens gehen 31 Tage für die ganze Herde und
  366 Tage für ein einzelnes Tier.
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
  Im Netz wandert er unverschlüsselt (HTTP). Das Programm gehört deshalb ins eigene Netz und nie per Portfreigabe ins
  Internet.
- Benutzer, Tokens und Gerätezugänge aus Horizon werden nie gelesen.

## Updates

Das Programm sieht beim Start und alle zwölf Stunden bei GitHub nach. Installiert wird nur auf Klick: Es lädt die neue
EXE, vergleicht die Prüfsumme, tauscht sich aus und startet neu. Startet die neue Version nicht, kommt die alte zurück.
Ohne Internet läuft alles andere normal weiter.

## Umstieg vom alten Horizon-Agent

Früher gab es im Meadow-Repo einen Windows-Dienst, der die Daten an Meadow geschickt hat. Reihenfolge ohne Lücke:

1. In Meadows `.env` vorübergehend `COW_SYNC_SOURCE=XLink` setzen und neu starten. Dann kommt der Bestand über XLink.
2. Den alten Dienst auf dem Horizon-PC mit seinem `uninstall.ps1` entfernen.
3. Meadow.Horizon einrichten wie oben, Meadow aktualisieren und `HORIZON_URL` und `HORIZON_KEY` eintragen.
4. `COW_SYNC_SOURCE` wieder entfernen und Meadow neu starten.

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
