using Core;
using Newtonsoft.Json;

namespace App;

public static class RosterFile
{
    public static async Task SaveAsync(string path, IEnumerable<Player> players, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (players is null) throw new ArgumentNullException(nameof(players));

        await File.WriteAllTextAsync(path, JsonConvert.SerializeObject(players), ct);
    }

    public static async Task<IReadOnlyList<Player>> LoadAsync(string path, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string read = await File.ReadAllTextAsync(path, ct);

        if (string.IsNullOrWhiteSpace(read)) return new List<Player>();

        return JsonConvert.DeserializeObject<List<Player>>(read) ?? new List<Player>();
    }
}