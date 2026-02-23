using DkrFrankfurt.Core.Models;

namespace DkrFrankfurt.Core.Interfaces;

public interface IClientService
{
    Task<Client> RegisterAsync(int facilityId, int? birthYear = null, Gender gender = Gender.Unknown);
    Task<Client?> GetByUuidAsync(Guid clientUuid);
    Task<IReadOnlyList<Client>> GetActivClientsAsync(int facilityId);
    Task<Client> UpdateAsync(Client client);
    Task DeactivateAsync(int clientId);
}
