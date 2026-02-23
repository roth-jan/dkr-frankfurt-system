using DkrFrankfurt.Core.Models;

namespace DkrFrankfurt.Core.Interfaces;

public interface ISessionService
{
    Task<Session> CheckInAsync(int clientId, int facilityId, SubstanceType substance, ConsumptionMethod method);
    Task<Session> CheckOutAsync(int sessionId);
    Task<IReadOnlyList<Session>> GetActiveSessionsAsync(int facilityId);
    Task<Session?> GetByIdAsync(int sessionId);
    Task<int> GetActiveCountAsync(int facilityId);
}
