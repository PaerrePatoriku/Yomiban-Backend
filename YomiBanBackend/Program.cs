using YomiBanBackend.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using YomiBanBackend.Bridge;
using YomiBanBackend.Handlers;

namespace YomiBanBackend;

class Program
{
    
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting the backend service...");

        await Host.CreateDefaultBuilder(args)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders(); //Prevent console spam.
            })
            .ConfigureServices(services =>
            {
                services.AddSingleton(new WebsocketListener());
                services.AddSingleton<IMessageBus, MessageBus>();
                services.AddSingleton<IWebsocketMessageBus, WebsocketMessageBus>();
                
                services.AddHostedService<WebsocketWorker>();
                services.AddHostedService<MessageHandler>();
                services.AddHostedService<ClientBridge>();
                
                
            })
            .RunConsoleAsync();

    }
}