using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Data;

public class GameRepository : IGameRepository
{
    private readonly BowlingDbContext _db;

    public GameRepository(BowlingDbContext db)
    {
        _db = db;
    }

    public void Add(GameSession session)
    {
        _db.GameSessions.Add(session);
    }

    public Task<GameSession?> GetWithPlayersAsync(Guid gameId, CancellationToken ct)
    {
        return _db.GameSessions
            .Include(g => g.Players.OrderBy(p => p.TurnOrder))
            .FirstOrDefaultAsync(g => g.GameSessionId == gameId, ct);
    }
}