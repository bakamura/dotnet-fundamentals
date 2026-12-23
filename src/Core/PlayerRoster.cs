namespace Core;

public class PlayerRoster
{
    public IReadOnlyList<Player> Players => _players;
    private readonly List<Player> _players = new();

    public PlayerRoster(List<Player> players)
    {
        foreach (var player in players) Add(player.Name, player.Level);
    }

    public void Add(string name, int level)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level must be at least 1.");
        _players.Add(new Player(name, level));
    }

    public IReadOnlyList<Player> TopByLevel(int count) =>
        _players.OrderByDescending(p => p.Level).Take(count).ToList();
}