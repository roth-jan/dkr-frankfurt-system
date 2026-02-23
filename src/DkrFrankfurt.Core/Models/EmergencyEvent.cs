namespace DkrFrankfurt.Core.Models;

/// <summary>
/// Notfallereignis waehrend einer Session.
/// Naloxon-Gabe, Notarzt, etc.
/// </summary>
public class EmergencyEvent
{
    public int Id { get; set; }

    public int SessionId { get; set; }
    public Session? Session { get; set; }

    /// <summary>Zeitpunkt des Notfalls</summary>
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    /// <summary>Art des Notfalls</summary>
    public EmergencyType Type { get; set; }

    /// <summary>Wurde Naloxon verabreicht?</summary>
    public bool NaloxoneAdministered { get; set; }

    /// <summary>Naloxon-Dosis in mg</summary>
    public decimal? NaloxoneDoseMg { get; set; }

    /// <summary>Wurde der Notarzt gerufen?</summary>
    public bool AmbulanceCalled { get; set; }

    /// <summary>Ergebnis des Notfalls</summary>
    public EmergencyOutcome Outcome { get; set; }

    /// <summary>Zustaendiges Personal</summary>
    public string? RespondingStaff { get; set; }

    public string? Notes { get; set; }
}

public enum EmergencyType
{
    Overdose = 0,
    Collapse = 1,
    Seizure = 2,
    AllergicReaction = 3,
    Wound = 4,
    Aggression = 5,
    Other = 99
}

public enum EmergencyOutcome
{
    ResolvedOnSite = 0,
    HospitalTransfer = 1,
    LeftAgainstAdvice = 2,
    Fatal = 3
}
