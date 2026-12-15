using System.Globalization;
using System.Net.Sockets;

Console.WriteLine("Je suis le client du restaurant");

using var client = new TcpClient();
await client.ConnectAsync("127.0.0.1", 5051);
using var stream = client.GetStream();
using var reader = new StreamReader(stream);
using var writer = new StreamWriter(stream) { AutoFlush = true };

// 1. menu? -> menu
await writer.WriteLineAsync("MENU?");
Console.WriteLine("\n=== MENU ===");
Console.WriteLine($"{"id",-4}{"plat",-12}{"prix",6}");
var ids = new HashSet<int>();
while (await reader.ReadLineAsync() is { } l && l != "MENU END")
{
    var f = l["MENU ".Length..].Split(';');
    ids.Add(int.Parse(f[0]));
    Console.WriteLine($"{f[0],-4}{f[1],-12}{f[2],6}");
}

// 2. commande? -> saisie id + nombre
Console.WriteLine("\n=== COMMANDE === (ligne vide pour terminer)");
while (true)
{
    Console.Write("commande (ex: 1:5,3:2) : ");
    var saisie = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(saisie)) break;
    await writer.WriteLineAsync($"COMMANDE {saisie.Trim()}");
    Console.WriteLine("  -> " + await reader.ReadLineAsync());
}

// 3. addition
await writer.WriteLineAsync("ADDITION");
Console.WriteLine("\n=== ADDITION ===");
while (await reader.ReadLineAsync() is { } r)
{
    if (r.StartsWith("LIGNE "))
    {
        var f = r["LIGNE ".Length..].Split(';');
        Console.WriteLine($"{f[0],-12} x{f[1],-3} {f[2],6}");
    }
    else if (r.StartsWith("TOTAL "))
    {
        Console.WriteLine($"{"TOTAL",-17} {r["TOTAL ".Length..],6}");
        break;
    }
}

// 4. stop
await writer.WriteLineAsync("STOP");
Console.WriteLine("\n" + await reader.ReadLineAsync());
