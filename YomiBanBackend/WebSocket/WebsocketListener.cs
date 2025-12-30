using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using YomiBanBackend.Handlers;
using System.Text.Json;

namespace YomiBanBackend.WebSocket;

public class WebsocketListener
{
    private ClientWebSocket _client;
    private CancellationTokenSource _cts;
    private Uri _uri;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    public Func<object, Task> OnDataReceived;
    public WebsocketListener()
    {

    }

    public async Task ConnectTo(string uri)
    {
        
        _uri = new Uri(uri);
        Console.WriteLine($"Connecting to {_uri}...");
        await ConnectAsync();
    }
    public async Task ConnectAsync()
    {
        
        _cts = new CancellationTokenSource();
        int retries = 0;
        bool successful = false;

        try
        {
            while (!successful)
            {
                try
                {
                    _client = new ClientWebSocket();
                    _client.Options.KeepAliveInterval = TimeSpan.FromSeconds(20);
                    
                    Console.WriteLine("Opening connection...");
                    await _client.ConnectAsync(_uri, _cts.Token);
                    successful = true;
                }
                catch (WebSocketException e)
                {
                    retries++;
                    Console.WriteLine($"Connection error:  {e.Message} {e.GetType()}");
                    await OnDataReceived($"[#{retries}] Connection failed to extraction program... Retrying in 5s..");
                    await Task.Delay(5000);
                }
            }
            await OnDataReceived($"Connection was successfully established! Waiting for data...");
            
            Console.WriteLine($"Connected to {_uri}");
            Task.Run(ReceiveLoop).ContinueWith(async t =>
            {
                Console.WriteLine("Receive loop error. Disconnecting...");
                await DisconnectAsync();
                
            });
            await SendMessageAsync(new { type = "subscribe", channel = "updates" });
        }
        catch (Exception ex)
        {
            await HandleError(ex);
            throw;
        }
    }

    private async Task ReceiveLoop()
    {
        var buffer = new ArraySegment<byte>(new byte[4096]);

        while (_client.State == WebSocketState.Open)
        {
            try
            {
                var result = await _client.ReceiveAsync(
                    buffer,
                    _cts.Token
                );

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(
                        buffer.Array, 0, result.Count
                    );
                    await HandleTextMessage(message);
                }
                else if (result.MessageType == WebSocketMessageType.Binary)
                {
                    
                    //Unused
                    await HandleBinaryMessage(
                        buffer.Array.Take(result.Count).ToArray()
                    );
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    await HandleClose(result);
                    break;
                }
            }
            catch (WebSocketException ex)
            {
                Console.WriteLine($"WebSocket error: {ex.Message}");
                await HandleError(ex);
                break;
            }
        }
    }

    public async Task SendMessageAsync(object message)
    {
        if (_client.State != WebSocketState.Open)
        {
            throw new InvalidOperationException("WebSocket is not connected");
        }

        var json = JsonSerializer.Serialize(message);
        var bytes = Encoding.UTF8.GetBytes(json);

        await _semaphore.WaitAsync();
        try
        {
            await _client.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                _cts.Token
            );
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task SendBinaryAsync(byte[] data)
    {
        if (_client.State != WebSocketState.Open)
        {
            throw new InvalidOperationException("WebSocket is not connected");
        }

        await _semaphore.WaitAsync();
        try
        {
            await _client.SendAsync(
                new ArraySegment<byte>(data),
                WebSocketMessageType.Binary,
                true,
                _cts.Token
            );
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task DisconnectAsync()
    {
        if (_client.State == WebSocketState.Open)
        {
            await _client.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Client disconnecting",
                CancellationToken.None
            );
        }

        _cts?.Cancel();
        _client?.Dispose();
    }

    private async Task HandleTextMessage(string message)
    {
        try
        {
            var json = JsonDocument.Parse(message);
            var type = json.RootElement.GetProperty("type").GetString();

            await OnDataReceived(json.RootElement);
        }
        catch (JsonException)
        {
            Console.WriteLine($"Plain text message: {message}");
        }
    }

    private async Task HandleBinaryMessage(byte[] data)
    {
        Console.WriteLine($"Received binary data: {data.Length} bytes");
        // Process binary data
    }

    private async Task HandleClose(WebSocketReceiveResult result)
    {
        Console.WriteLine($"Connection closed: {result.CloseStatus} - {result.CloseStatusDescription}");
    }

    private async Task HandleError(Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}. ");

    }
}