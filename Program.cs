var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/ping", async (string host) =>
{
    try
    {
        using var ping = new System.Net.NetworkInformation.Ping();
        var reply = await ping.SendPingAsync(host, 2000);
        return Results.Ok(new { host, status = reply.Status.ToString(), ms = reply.RoundtripTime });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { host, error = ex.GetType().Name });
    }
});

app.MapGet("/port", async (string host, int  port) =>
{
    using var client = new System.Net.Sockets.TcpClient();
    var sw = System.Diagnostics.Stopwatch.StartNew();
    try
    {
        await client.ConnectAsync(host, port);
        return new { host, port, open = true, ms = sw.ElapsedMilliseconds };

    }
    catch
    {
        return new { host, port, open = false, ms = sw.ElapsedMilliseconds };
    }

});
app.Run();
