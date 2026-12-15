using System.Globalization;
using System.Net;
using System.Net.Sockets;

// Menu du restaurant (table "menu" du diagramme)
var menu = new Dictionary<int, (string Plat, decimal Prix)>
{
    [1] = ("Café", 10m),
    [2] = ("Thé", 12m),
    [3] = ("Croissant", 8m),
};

var listener = new TcpListener(IPAddress.Loopback, 5051);
listener.Start();
Console.WriteLine("Serveur restaurant démarré sur 127.0.0.1:5051 (Ctrl+C pour arrêter)");

while (true)
{
    var client = await listener.AcceptTcpClientAsync();
    Console.WriteLine("Client connecté");
    _ = Task.Run(() => HandleClient(client));
}

async Task HandleClient(TcpClient client)
{
    try
    {
        using var _ = client;
        using var stream = client.GetStream();
        using var reader = new StreamReader(stream);
        using var writer = new StreamWriter(stream) { AutoFlush = true };

        // Table "commande" de ce client : id -> nombre
        var commande = new Dictionary<int, int>();

        while (await reader.ReadLineAsync() is { } ligne)
        {
            var parts = ligne.Split(' ', 2, StringSplitOptions.TrimEntries);
            switch (parts[0].ToUpperInvariant())
            {
                case "MENU?":
                    foreach (var (id, (plat, prix)) in menu)
                        await writer.WriteLineAsync($"MENU {id};{plat};{prix.ToString(CultureInfo.InvariantCulture)}");
                    await writer.WriteLineAsync("MENU END");
                    break;

                case "COMMANDE":
                    // COMMANDE <id>:<nombre>[,<id>:<nombre>...]   ex: COMMANDE 1:5,3:2
                    // Tout ou rien : si un item est invalide, rien n'est ajouté.
                    var items = new List<(int Id, int Nb)>();
                    var valide = parts.Length > 1;
                    if (valide)
                        foreach (var item in parts[1].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                        {
                            var kv = item.Split(':');
                            if (kv.Length == 2
                                && int.TryParse(kv[0], out var cid) && menu.ContainsKey(cid)
                                && int.TryParse(kv[1], out var nb) && nb > 0)
                                items.Add((cid, nb));
                            else { valide = false; break; }
                        }
                    if (valide && items.Count > 0)
                    {
                        foreach (var (cid, nb) in items)
                            commande[cid] = commande.GetValueOrDefault(cid) + nb;
                        await writer.WriteLineAsync("OK " + string.Join(", ", items.Select(i => $"{menu[i.Id].Plat} x{i.Nb}")));
                    }
                    else
                        await writer.WriteLineAsync("ERREUR commande invalide (format: id:nombre,id:nombre)");
                    break;

                case "ADDITION":
                    decimal total = 0;
                    foreach (var (id, nombre) in commande)
                    {
                        var (plat, prix) = menu[id];
                        var sous = prix * nombre;
                        total += sous;
                        await writer.WriteLineAsync($"LIGNE {plat};{nombre};{sous.ToString(CultureInfo.InvariantCulture)}");
                    }
                    await writer.WriteLineAsync($"TOTAL {total.ToString(CultureInfo.InvariantCulture)}");
                    commande.Clear();
                    break;

                case "STOP":
                    await writer.WriteLineAsync("BYE");
                    Console.WriteLine("Client déconnecté (stop)");
                    return;

                default:
                    await writer.WriteLineAsync("ERREUR commande inconnue");
                    break;
            }
        }
    }
    catch (Exception e) when (e is IOException or SocketException)
    {
        Console.WriteLine($"Connexion perdue : {e.Message}");
    }
}
