var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/ping", async (string host) =>
{
    using var ping = new System.Net.NetworkInformation.Ping();
    var reply = await ping.SendPingAsync(host);
    return new { host, status = reply.Status.ToString(), ms = reply.RoundtripTime };
});

app.Run();
