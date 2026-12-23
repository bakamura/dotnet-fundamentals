namespace Core;

public class PlayerRoster
{
    public IReadOnlyList<Player> Players => _players;
    private List<Player> _players = new ();

    public void Add(string name, int level)
    {
        if(string.IsNullOrEmpty(name))
            throw new ArgumentNullException($"{nameof(PlayerRoster)} Name cannot be null or empty.");
        if(level < 1)
            throw new ArgumentOutOfRangeException($"{nameof(PlayerRoster)} Level must be greater than 0.");
        _players.Add(new Player(name, level));
    }

    public IReadOnlyList<Player> TopByLevel(int count) => 
        _players.OrderByDescending(p => p.Level).Take(count).ToList();
}