using YomiBanBackend.Bridge;

namespace YomiBanBackend.WebSocket;
using Microsoft.Extensions.Hosting;
public class WebsocketWorker : BackgroundService
{
    private readonly WebsocketListener _listener;
    private readonly IWebsocketMessageBus _messageBus;
    private readonly IMessageBus _iobus;
    public WebsocketWorker(WebsocketListener listener,
                    IWebsocketMessageBus messageBus,
                    IMessageBus iobus)
    {
        _listener = listener;
        _messageBus = messageBus;
        _iobus =  iobus;
        _listener.OnDataReceived = async d =>
        {
            await _messageBus.WsIncomingWriter.WriteAsync(d);
        };
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var msg in _iobus.FromApp.ReadAllAsync(stoppingToken))
        {
            Console.WriteLine("Received message: " + msg.type + msg.value);
            if (msg.type == ClientRpcMessageType.Connect)
                await _listener.ConnectTo(msg.value);
            if  (msg.type == ClientRpcMessageType.Disconnect)
                await _listener.DisconnectAsync();
        }

    }
}