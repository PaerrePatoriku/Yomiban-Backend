using System.Threading.Channels;

namespace YomiBanBackend.Bridge;

/*
 * STDIO:
 * Input from electron. Settings probably? Edit websocket connection config. Output formatting
 * Output to electron - Data from websocket
 * Input to websocket - Connection
 * Output from websocket - data to give to electron app
 */
public interface IMessageBus
{
    ChannelReader<object> ToApp { get;  }
    ChannelWriter<object> ToAppWriter { get;  }
    
    ChannelReader<ClientRpcMessage> FromApp { get;  }
    ChannelWriter<ClientRpcMessage> FromAppWriter { get;  }
    
}