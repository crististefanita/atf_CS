using System.Text.Json;

if (args.Length != 2) return 2;
var mode = args[0];
var directory = args[1];
Directory.CreateDirectory(directory);
File.WriteAllText(Path.Combine(directory, "ready.txt"), "ready");
var count = 0;
while (await Console.In.ReadLineAsync() is { } line)
{
    using var frame = JsonDocument.Parse(line);
    var id = frame.RootElement.GetProperty("id").GetInt64();
    count++;
    File.AppendAllText(Path.Combine(directory, "received.txt"), id + "\n");
    if (mode == "exit") { Console.Error.WriteLine("Owned transport fixture terminated"); return 17; }
    if (mode == "hold") await Task.Delay(Timeout.InfiniteTimeSpan);
    if (mode == "malformed") { Console.WriteLine("{incomplete"); await Console.Out.FlushAsync(); continue; }
    if (mode == "delay") await Task.Delay(125);
    var reject = mode == "reject-once" && count == 1;
    Console.WriteLine(JsonSerializer.Serialize(new Dictionary<string, object>
    {
        ["version"] = mode == "version-text" ? "1" : 1,
        ["id"] = mode == "wrong-id" ? id + 1 : id,
        ["ok"] = !reject,
        ["error"] = reject ? "Owned request refusal" : "",
        ["result"] = new { accepted = true }
    }));
    await Console.Out.FlushAsync();
}
return 0;
