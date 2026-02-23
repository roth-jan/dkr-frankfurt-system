namespace DkrFrankfurt.Core.Models;

/// <summary>
/// Konsumvorgang mit 30-Minuten-Timer.
/// Kernentitaet des Systems.
/// </summary>
public class Session
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int FacilityId { get; set; }
    public Facility? Facility { get; set; }

    /// <summary>Check-In Zeitpunkt</summary>
    public DateTime CheckInAt { get; set; } = DateTime.UtcNow;

    /// <summary>Check-Out Zeitpunkt (null = noch aktiv)</summary>
    public DateTime? CheckOutAt { get; set; }

    /// <summary>Konsumierte Substanz</summary>
    public SubstanceType Substance { get; set; }

    /// <summary>Art der Applikation</summary>
    public ConsumptionMethod Method { get; set; }

    /// <summary>Platz-Nummer in der Einrichtung</summary>
    public int? SeatNumber { get; set; }

    /// <summary>Session-Status</summary>
    public SessionStatus Status { get; set; } = SessionStatus.Active;

    /// <summary>Notizen des Personals</summary>
    public string? Notes { get; set; }

    /// <summary>Notfall waehrend dieser Session?</summary>
    public ICollection<EmergencyEvent> Emergencies { get; set; } = new List<EmergencyEvent>();
}

public enum SubstanceType
{
    Unknown = 0,
    Heroin = 1,
    Cocaine = 2,
    Crack = 3,
    Speedball = 4,
    Methamphetamine = 5,
    Other = 99
}

public enum ConsumptionMethod
{
    Unknown = 0,
    Intravenous = 1,
    Nasal = 2,
    Inhalation = 3,
    Oral = 4
}

public enum SessionStatus
{
    Active = 0,
    Completed = 1,
    Emergency = 2,
    TimedOut = 3
}
