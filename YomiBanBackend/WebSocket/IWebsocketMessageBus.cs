using System.Threading.Channels;

namespace YomiBanBackend.WebSocket;

public interface IWebsocketMessageBus
{ 
    ChannelReader<object> WsIncoming { get; }
    ChannelWriter<object> WsIncomingWriter { get; }
}