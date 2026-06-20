using System.Text.Json.Serialization;

namespace YomiBanBackend.Bridge;

//Very simplistic control. Type of message controlled simply by an enum
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ClientRpcMessageType
{
    Connect,
    Disconnect,
    TestMode,
}
public class ClientRpcMessage
{
    public ClientRpcMessageType type { get; set; }
    public string value { get; set; }
}