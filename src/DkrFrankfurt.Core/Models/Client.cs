namespace DkrFrankfurt.Core.Models;

/// <summary>
/// Klient im Drogenkonsumraum - anonymisiert per UUID.
/// Keine Klarnamen, DSGVO-konform.
/// </summary>
public class Client
{
    public int Id { get; set; }

    /// <summary>Anonyme Kennung fuer den Klienten</summary>
    public Guid ClientUuid { get; set; } = Guid.NewGuid();

    /// <summary>Geburtsjahr (nicht Geburtsdatum!) fuer Statistik</summary>
    public int? BirthYear { get; set; }

    /// <summary>Geschlecht (m/w/d/unbekannt) - fuer TDI-Export</summary>
    public Gender Gender { get; set; } = Gender.Unknown;

    /// <summary>Erstregistrierung</summary>
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    /// <summary>Einrichtung der Erstregistrierung</summary>
    public int FacilityId { get; set; }
    public Facility? Facility { get; set; }

    /// <summary>Ist der Klient aktuell aktiv/nicht gesperrt?</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Alle Sessions dieses Klienten</summary>
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}

public enum Gender
{
    Unknown = 0,
    Male = 1,
    Female = 2,
    Diverse = 3
}
