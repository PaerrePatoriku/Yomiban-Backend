using System.Threading.Channels;

namespace YomiBanBackend.Bridge;

public class MessageBus : IMessageBus
{
    private readonly Channel<object> _toApp = Channel.CreateUnbounded<object>();
    private readonly Channel<ClientRpcMessage> _fromApp = Channel.CreateUnbounded<ClientRpcMessage>();
    
    public ChannelReader<object> ToApp => _toApp.Reader;
    public ChannelWriter<object> ToAppWriter => _toApp.Writer;
    public ChannelReader<ClientRpcMessage> FromApp => _fromApp.Reader;
    public ChannelWriter<ClientRpcMessage> FromAppWriter => _fromApp.Writer;
}