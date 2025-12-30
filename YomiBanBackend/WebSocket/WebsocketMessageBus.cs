using System.Threading.Channels;

namespace YomiBanBackend.WebSocket;

public class WebsocketMessageBus : IWebsocketMessageBus
{
    private readonly Channel<object> _wsIncoming =
        Channel.CreateUnbounded<object>();
    public ChannelReader<object> WsIncoming => _wsIncoming.Reader;
    public ChannelWriter<object> WsIncomingWriter =>  _wsIncoming.Writer;
    
}