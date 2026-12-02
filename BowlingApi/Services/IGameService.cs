using BowlingApi.DTO;

namespace BowlingApi.Services;

public interface IGameService
{
    Task<StartGameResponse> StartAsync(RegisterPlayersRequest request, CancellationToken ct);
}