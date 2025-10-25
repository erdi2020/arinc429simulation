using Microsoft.AspNetCore.SignalR;

public class ArincHub : Hub
{
    public async Task BroadcastWord(string sender, uint word)
    {
        await Clients.All.SendAsync("ReceiveWord", sender, word);
    }
}
