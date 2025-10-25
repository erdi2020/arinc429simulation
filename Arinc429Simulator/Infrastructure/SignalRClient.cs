using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;

public class SignalRClient
{
    private HubConnection connection;

    public async Task InitializeAsync()
    {
        connection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5290/arincHub")
            .WithAutomaticReconnect()
            .Build();

        await connection.StartAsync();
        Console.WriteLine("✅ Connected to SignalR hub.");
    }

    public async Task SendWordAsync(string sender, uint word)
    {
        if (connection.State == HubConnectionState.Connected)
        {
            await connection.InvokeAsync("BroadcastWord", sender, word);
            Console.WriteLine($"📡 Sent: {sender} - 0x{word:X8}");
        }
        else
        {
            Console.WriteLine("⚠️ SignalR connection is not active.");
        }
    }
}
