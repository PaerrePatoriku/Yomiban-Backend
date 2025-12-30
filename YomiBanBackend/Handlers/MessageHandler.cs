using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using Microsoft.Extensions.Hosting;
using YomiBanBackend.Bridge;
using YomiBanBackend.WebSocket;

namespace YomiBanBackend.Handlers;

public class MessageHandler : BackgroundService
{
    private readonly IWebsocketMessageBus _incomingBus;
    private readonly IMessageBus _outgoingBus;

    public MessageHandler(IMessageBus outgoingBus, IWebsocketMessageBus incomingBus)
    {
        _outgoingBus = outgoingBus;
        _incomingBus = incomingBus;
    }

    public object HandleData(object obj)
    {
        string _text = "";
        if (obj is JsonElement)
        {
            JsonElement element = obj is JsonElement ? (JsonElement)obj : default;
            _text = element.GetProperty("sentence").ToString();            
        }
        else
        {
            _text = obj.ToString();
        }

        var sentence = new Sentence(_text);
        var options = new JsonSerializerOptions()
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
        return JsonSerializer.Serialize(sentence, options);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var msg in _incomingBus.WsIncoming.ReadAllAsync(stoppingToken))
        {
            try
            {
                var result = HandleData(msg);
                await _outgoingBus.ToAppWriter.WriteAsync(result, stoppingToken);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}