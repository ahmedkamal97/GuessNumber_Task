using Guess.Data;
using Microsoft.EntityFrameworkCore;

namespace Game.API;

public interface IGame
{
    void StartGame(int userId);
    Task<string> MakeGuessAsync(GuessDto guess);
}

public class GameImplementation : IGame
{
    private readonly UserDbContext _db;
    private static readonly Dictionary<int, (int Number, int Attempts)> GameState = new();

    public GameImplementation(UserDbContext db) => _db = db;

    public void StartGame(int userId)
    {
        GameState[userId] = (new Random().Next(1, 44), 0);
    }

    public async Task<string> MakeGuessAsync(GuessDto guess)
    {
        if (!GameState.ContainsKey(guess.UserId)) return "Game not started";

        var state = GameState[guess.UserId];
        state.Attempts++;
        GameState[guess.UserId] = state;

        if (guess.Number < state.Number) return "Higher";
        if (guess.Number > state.Number) return "Lower";

        var user = await _db.Users.FindAsync(guess.UserId);
        if (user != null && (user.LowestGuesses == null || state.Attempts < user.LowestGuesses))
        {
            user.LowestGuesses = state.Attempts;
            await _db.SaveChangesAsync();
        }

        GameState.Remove(guess.UserId);
        return $"Correct! Attempts: {state.Attempts}";
    }
}

public record GuessDto(int UserId, int Number);

