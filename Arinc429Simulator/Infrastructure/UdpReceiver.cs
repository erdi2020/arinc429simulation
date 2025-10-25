using System.Net;
using System.Net.Sockets;
using Core.Interfaces;

public class UdpReceiver
{
    private readonly UdpClient _listener;
    private readonly IDecoder _decoder;
    private readonly IArincReceiver _receiver;

    public UdpReceiver(int port, IDecoder decoder, IArincReceiver receiver)
    {
        // Create socket manually to set options before binding
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        socket.Bind(new IPEndPoint(IPAddress.Any, port));

        _listener = new UdpClient { Client = socket };
        _decoder = decoder;
        _receiver = receiver;
    }

    public async Task StartAsync(CancellationToken token)
    {
        Console.WriteLine($"[{_receiver.Name}] Listening on UDP port {_listener.Client.LocalEndPoint}");

        while (!token.IsCancellationRequested)
        {
            var result = await _listener.ReceiveAsync();
            byte[] bytes = result.Buffer;

            if (bytes.Length == 4)
            {
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(bytes);

                uint word = BitConverter.ToUInt32(bytes, 0);
                _receiver.Receive("UDP", word);
            }
        }
    }
}
