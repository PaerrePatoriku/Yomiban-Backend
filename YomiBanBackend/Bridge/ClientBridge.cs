using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Hosting;

namespace YomiBanBackend.Bridge;

public class ClientBridge : BackgroundService
{
    private readonly IMessageBus _bus;

    public ClientBridge(IMessageBus bus)
    {
        _bus = bus;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var reader = new StreamReader(Console.OpenStandardInput());
        
        using var writer = new StreamWriter(Console.OpenStandardOutput())
        {
            AutoFlush =  true
        };

        var rt = Task.Run(async () =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var l = await reader.ReadLineAsync();
                if (l == null)
                {
                    Console.Error.WriteLine("stream input line is null!");
                    break;
                }
                await _bus.ToAppWriter.WriteAsync($"Received message: {l}",  stoppingToken);
                try
                {
                    var message = JsonSerializer.Deserialize<ClientRpcMessage>(l);
                    Console.WriteLine($"Full message {JsonSerializer.Serialize(message)}");
                    await _bus.FromAppWriter.WriteAsync(message, stoppingToken);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);

                }

                
            }
        }, stoppingToken);

        var wt = Task.Run(async () =>
        {
            await foreach (var msg in _bus.ToApp.ReadAllAsync(stoppingToken))
            {
                await writer.WriteLineAsync(msg.ToString());
            }
        }, stoppingToken);
        
        await Task.WhenAll(rt, wt);
    }
}