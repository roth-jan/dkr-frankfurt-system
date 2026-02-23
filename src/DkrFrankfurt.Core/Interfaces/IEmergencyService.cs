using DkrFrankfurt.Core.Models;

namespace DkrFrankfurt.Core.Interfaces;

public interface IEmergencyService
{
    Task<EmergencyEvent> ReportAsync(int sessionId, EmergencyType type, bool naloxoneAdministered = false);
    Task<EmergencyEvent> ResolveAsync(int emergencyId, EmergencyOutcome outcome, string? notes = null);
    Task<IReadOnlyList<EmergencyEvent>> GetActiveEmergenciesAsync(int facilityId);
    Task<IReadOnlyList<EmergencyEvent>> GetHistoryAsync(int facilityId, DateTime from, DateTime to);
}
