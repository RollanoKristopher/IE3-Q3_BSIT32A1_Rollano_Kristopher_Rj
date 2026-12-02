using BowlingApi.Data;
using BowlingApi.DTO;

namespace BowlingApi.Services;

public class GameService : IGameService
{
    private const int MinPlayers = 2;
    private const int MaxPlayers = 6;
    private const int Frames = 10;

    private readonly IGameRepository _games;
    private readonly IUnitOfWork _uow;

    public GameService(IGameRepository games, IUnitOfWork uow)
    {
        _games = games;
        _uow = uow;
    }

    public async Task<StartGameResponse> StartAsync(RegisterPlayersRequest request, CancellationToken ct)
    {
        var names = (request.Players ?? Array.Empty<string>())
            .Select(n => (n ?? string.Empty).Trim())
            .ToArray();

        if (names.Length < MinPlayers || names.Length > MaxPlayers)
            throw new ArgumentException($"Between {MinPlayers} and {MaxPlayers} players are required.");

        if (names.Any(string.IsNullOrEmpty))
            throw new ArgumentException("Player names must not be empty.");

        // Random turn order 1..N, shuffled once per game
        var order = Enumerable.Range(1, names.Length)
            .OrderBy(_ => Random.Shared.Next())
            .ToArray();

        var session = new GameSession
        {
            GameSessionId = Guid.NewGuid(),
            Status = "InProgress"
        };

        for (int i = 0; i < names.Length; i++)
        {
            var player = new Player
            {
                PlayerId = Guid.NewGuid(),
                GameSessionId = session.GameSessionId,
                Name = names[i],
                TurnOrder = order[i]
            };

            // Each player gets F1..F10 up front, with empty ScoreText until posted
            for (int f = 1; f <= Frames; f++)
            {
                player.Turns.Add(new Turn
                {
                    TurnId = $"F{f}",
                    TurnNumber = f,
                    GameSessionId = session.GameSessionId,
                    PlayerId = player.PlayerId,
                    ScoreText = string.Empty
                });
            }

            session.Players.Add(player);
        }

        await _uow.ExecuteInTransactionAsync(() =>
        {
            _games.Add(session);
            return Task.CompletedTask;
        }, ct);

        return new StartGameResponse
        {
            GameId = session.GameSessionId,
            SessionId = session.GameSessionId,
            Status = session.Status,
            Players = session.Players
                .OrderBy(p => p.TurnOrder)
                .Select(p => new PlayerDto
                {
                    PlayerId = p.PlayerId,
                    Name = p.Name,
                    TurnOrder = p.TurnOrder
                })
                .ToList()
        };
    }
}