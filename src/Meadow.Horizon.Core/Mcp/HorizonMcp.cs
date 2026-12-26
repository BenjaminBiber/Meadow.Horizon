using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Meadow.Horizon.Data;
using ModelContextProtocol;

namespace Meadow.Horizon.Mcp;

internal static class HorizonMcp
{
    public const string Path = "/mcp";

    /// <summary>Kleiner als in der API: jede Zeile landet im Kontext des Modells.</summary>
    public const int DefaultLimit = 100;

    public const string Instructions = """
        Lesender Zugriff auf Lely Horizon, das Herdenmanagement eines Milchviehbetriebs mit Melkrobotern.
        Es gibt keine Werkzeuge zum Schreiben.

        - Menschen nennen ein Tier nach der Halsbandnummer (collarNumber), nach Ohrmarke oder Namen. Alle anderen
          Werkzeuge erwarten die interne animalId. Deshalb zuerst find_animals aufrufen.
        - Fuer Fragen zu einem einzelnen Tier ist get_animal der beste Einstieg,
          fuer Fragen zur ganzen Herde get_herd_days, fuer den Stand von eben get_current_state.
        - Alle Zeiten sind Ortszeit des Hofs. from und to sind Tage und zaehlen beide mit.
        - Ohne Zeitraum liefern Milch, Aktivitaet, Futter, Herdentage und Roboter die letzten sieben Tage.
        - Tageswerte von heute sind noch unvollstaendig.
        - Steht die Einheit nicht im Feldnamen, ist sie nicht belegt: dann im Zweifel dazusagen. Zeiten je Melkung
          sind vermutlich Sekunden.
        - Ist hasMore gesetzt, fehlen Zeilen: mit offset weiterlesen oder enger filtern, bevor Summen gebildet werden.
        - LF, LR, RF, RR sind die Euterviertel links vorne, links hinten, rechts vorne, rechts hinten.
        - Auffaelligkeiten sind Hinweise von Horizon, keine tieraerztlichen Diagnosen.
        """;

    public static readonly JsonSerializerOptions Json = new(McpJsonUtilities.DefaultOptions)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // Das Ergebnis geht an ein Modell, nicht in eine Webseite: Umlaute bleiben lesbar.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Nur eine McpException kommt mit ihrem Text beim Modell an, alles andere wird verschluckt.</summary>
    public static async Task<T> RunAsync<T>(Func<Task<T>> query)
    {
        try
        {
            return await query();
        }
        catch (Exception ex) when (ex is InvalidRequestException or HorizonUnavailableException)
        {
            throw new McpException(ex.Message, ex);
        }
    }

    public static ListFilter Filter(
        DateOnly? from, DateOnly? to, int? limit, int? offset, int? animalId = null, int? deviceId = null) => new()
    {
        AnimalId = animalId,
        DeviceId = deviceId,
        From = from,
        To = to,
        Limit = limit ?? DefaultLimit,
        Offset = offset,
    };
}

/// <summary>Beschreibungen, die sich in vielen Werkzeugen wiederholen.</summary>
internal static class Descriptions
{
    public const string AnimalId = "Interne animalId aus find_animals, nicht die Halsbandnummer.";
    public const string AnimalFilter = "Nur dieses Tier (animalId aus find_animals). Leer: ganze Herde.";
    public const string DeviceFilter = "Nur dieses Gerät (deviceId aus list_robots). Leer: alle.";
    public const string From = "Erster Tag, einschließlich (JJJJ-MM-TT).";
    public const string To = "Letzter Tag, einschließlich (JJJJ-MM-TT).";
    public const string Limit = "Höchstzahl Zeilen, 1 bis 5000. Ohne Angabe 100.";
    public const string Offset = "So viele Zeilen überspringen.";
}
