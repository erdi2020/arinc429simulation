using System.Net;
using System.Net.Sockets;
using Core.Interfaces;

public class UdpMulticastReceiver
{
    private readonly UdpClient _listener;
    private readonly IDecoder _decoder;
    private readonly IArincReceiver _receiver;

    public UdpMulticastReceiver(string multicastIp, int port, IDecoder decoder, IArincReceiver receiver)
    {
        _listener = new UdpClient();

        _listener.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _listener.ExclusiveAddressUse = false;
        _listener.Client.Bind(new IPEndPoint(IPAddress.Any, port));

        _listener.JoinMulticastGroup(IPAddress.Parse(multicastIp));

        _decoder = decoder;
        _receiver = receiver;
    }

    public async Task StartAsync(CancellationToken token)
    {
        Console.WriteLine($"[{_receiver.Name}] Joined multicast group and listening on port {_listener.Client.LocalEndPoint}");

        while (!token.IsCancellationRequested)
        {
            var result = await _listener.ReceiveAsync();
            byte[] bytes = result.Buffer;

            if (bytes.Length == 4)
            {
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(bytes);

                uint word = BitConverter.ToUInt32(bytes, 0);
                _receiver.Receive("Multicast", word);
            }
        }
    }
}
