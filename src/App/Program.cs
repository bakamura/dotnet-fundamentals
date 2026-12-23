using App;
using Core;
using Newtonsoft.Json;

CancellationTokenSource cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, eventArgs) => cts.Cancel();

List<Player> players =
[
    new("Aria", 12),
    new("Bolt", 7),
    new("Cinder", 25),
    new("Dax", 18),
    new("Ember", 3),
    new("Zed", 0),
];

async Task SaveRoster(string path)
{
    PlayerRoster playerRoster = new();
    foreach (var player in players)
        try
        {
            playerRoster.Add(player.Name, player.Level);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }

    await RosterFile.SaveAsync(path, playerRoster.Players, cts.Token);
    Console.WriteLine($"Saved {playerRoster.Players.Count} players to roster.json");

    IReadOnlyList<Player> readPlayers = await RosterFile.LoadAsync(path, cts.Token);
    Console.WriteLine($"Round-trip equal: {playerRoster.Players.SequenceEqual(readPlayers)}");
}

async Task LoadRoster(string path)
{
    IReadOnlyList<Player> readPlayers = await RosterFile.LoadAsync(path, cts.Token);
    Console.WriteLine($"Loaded {readPlayers.Count} players");

    PlayerRoster playerRoster = new();
    foreach (var player in readPlayers) playerRoster.Add(player.Name, player.Level);
    IReadOnlyList<Player> topPlayers = playerRoster.TopByLevel(3);
    for (int i = 0; i < topPlayers.Count; i++)
        Console.WriteLine($"{i + 1}. {topPlayers[i].Name} ({topPlayers[i].Level})");
}

if (args.Length > 0)
    switch (args[0])
    {
        case "save":
            if (args.Length > 1)
            {
                await SaveRoster(args[1]);
                return 0;
            }

            Console.WriteLine("Error: Missing arguments.");
            return 1;
        case "load":
            if (args.Length > 1)
            {
                try
                {
                    await LoadRoster(args[1]);
                }
                catch (FileNotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                    return 1;
                }
                catch (JsonReaderException ex)
                {
                    Console.WriteLine(ex.Message);
                    return 1;
                }

                return 0;
            }

            Console.WriteLine("Error: Missing arguments.");
            return 1;
    }

Console.WriteLine("Unknown command.");
return 2;