namespace BowlingApi.Data;

public interface IGameRepository
{
    void Add(GameSession session);

    Task<GameSession?> GetWithPlayersAsync(Guid gameId, CancellationToken ct);
}