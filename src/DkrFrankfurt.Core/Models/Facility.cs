namespace DkrFrankfurt.Core.Models;

/// <summary>
/// Drogenkonsumraum-Einrichtung in Frankfurt.
/// 4 Standorte: Elbestrasse, Eastside, La Strada, Niddastrasse
/// </summary>
public class Facility
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    /// <summary>Maximale gleichzeitige Konsumplaetze</summary>
    public int Capacity { get; set; }

    /// <summary>Oeffnungszeit</summary>
    public TimeOnly OpeningTime { get; set; }

    /// <summary>Schliessungszeit</summary>
    public TimeOnly ClosingTime { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<Client> RegisteredClients { get; set; } = new List<Client>();
}
