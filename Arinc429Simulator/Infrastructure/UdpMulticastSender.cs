using System.Net;
using System.Net.Sockets;
using Core.Interfaces;

public class UdpMulticastSender : IUdpSender
{
    private readonly UdpClient _client;
    private readonly IPEndPoint _multicastEndPoint;

    public UdpMulticastSender(string multicastIp, int port)
    {
        _client = new UdpClient();
        _multicastEndPoint = new IPEndPoint(IPAddress.Parse(multicastIp), port);
    }

    public void Send(uint word)
    {
        byte[] bytes = BitConverter.GetBytes(word);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);

        _client.Send(bytes, bytes.Length, _multicastEndPoint);
    }
}
