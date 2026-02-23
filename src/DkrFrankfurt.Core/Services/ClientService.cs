using DkrFrankfurt.Core.Interfaces;
using DkrFrankfurt.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DkrFrankfurt.Core.Services;

public class ClientService : IClientService
{
    private readonly IDbContextFactory<Data.DkrDbContext> _dbFactory;

    public ClientService(IDbContextFactory<Data.DkrDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<Client> RegisterAsync(int facilityId, int? birthYear = null, Gender gender = Gender.Unknown)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var client = new Client
        {
            FacilityId = facilityId,
            BirthYear = birthYear,
            Gender = gender
        };

        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> GetByUuidAsync(Guid clientUuid)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Clients
            .Include(c => c.Facility)
            .FirstOrDefaultAsync(c => c.ClientUuid == clientUuid);
    }

    public async Task<IReadOnlyList<Client>> GetActivClientsAsync(int facilityId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Clients
            .Where(c => c.FacilityId == facilityId && c.IsActive)
            .OrderByDescending(c => c.RegisteredAt)
            .ToListAsync();
    }

    public async Task<Client> UpdateAsync(Client client)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Clients.Update(client);
        await db.SaveChangesAsync();
        return client;
    }

    public async Task DeactivateAsync(int clientId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var client = await db.Clients.FindAsync(clientId);
        if (client is not null)
        {
            client.IsActive = false;
            await db.SaveChangesAsync();
        }
    }
}
