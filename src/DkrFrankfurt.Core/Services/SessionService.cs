using DkrFrankfurt.Core.Interfaces;
using DkrFrankfurt.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DkrFrankfurt.Core.Services;

public class SessionService : ISessionService
{
    private readonly IDbContextFactory<Data.DkrDbContext> _dbFactory;

    public SessionService(IDbContextFactory<Data.DkrDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<Session> CheckInAsync(int clientId, int facilityId, SubstanceType substance, ConsumptionMethod method)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var session = new Session
        {
            ClientId = clientId,
            FacilityId = facilityId,
            Substance = substance,
            Method = method,
            Status = SessionStatus.Active
        };

        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        return session;
    }

    public async Task<Session> CheckOutAsync(int sessionId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var session = await db.Sessions.FindAsync(sessionId)
            ?? throw new InvalidOperationException($"Session {sessionId} nicht gefunden.");

        session.CheckOutAt = DateTime.UtcNow;
        session.Status = SessionStatus.Completed;
        await db.SaveChangesAsync();
        return session;
    }

    public async Task<IReadOnlyList<Session>> GetActiveSessionsAsync(int facilityId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Sessions
            .Include(s => s.Client)
            .Where(s => s.FacilityId == facilityId && s.Status == SessionStatus.Active)
            .OrderBy(s => s.CheckInAt)
            .ToListAsync();
    }

    public async Task<Session?> GetByIdAsync(int sessionId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Sessions
            .Include(s => s.Client)
            .Include(s => s.Emergencies)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
    }

    public async Task<int> GetActiveCountAsync(int facilityId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Sessions
            .CountAsync(s => s.FacilityId == facilityId && s.Status == SessionStatus.Active);
    }
}
