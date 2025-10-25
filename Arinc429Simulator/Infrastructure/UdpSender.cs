using System.Net;
using System.Net.Sockets;
using Core.Interfaces;

public class UdpSender : IUdpSender
{
    private readonly UdpClient _client;
    private readonly IPEndPoint _broadcastEndPoint;

    public UdpSender(int port)
    {
        _client = new UdpClient();
        _client.EnableBroadcast = true;
        _broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, port);
    }

    public void Send(uint word)
    {
        byte[] bytes = BitConverter.GetBytes(word);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);

        _client.Send(bytes, bytes.Length, _broadcastEndPoint);
    }


}
