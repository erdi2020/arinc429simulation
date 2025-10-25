using System.Text.Json;
using Core.Interfaces;
using Core.Services;
using Core.Models;
using Infrastructure;
using Microsoft.AspNetCore.SignalR.Client;

class Program
{
    static async Task Main(string[] args)
    {


        var config = ConfigLoader.Load("config.json");
        var signalClient = new SignalRClient();
        await signalClient.InitializeAsync(); 

        var encoder = new ArincEncoder();
        var decoder = new ArincDecoder();
        var bus = new ArincBus();
        var multicastSender = new UdpMulticastSender(config.MulticastIp, config.Port);

        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) => { cts.Cancel(); e.Cancel = true; };

        var transmitterTasks = new List<Task>();
        foreach (var tx in config.Transmitters)
        {
            var transmitter = new ArincTransmitter(tx.Name, bus, encoder, tx.IntervalMs, multicastSender,signalClient, tx.Label);
            bus.RegisterDevice(transmitter);
            transmitterTasks.Add(transmitter.StartAsync(cts.Token));
        }

        var receiverTasks = new List<Task>();
        foreach (var rx in config.Receivers)
        {
            var receiver = new ArincReceiver(rx.Name, decoder, rx.FilterLabel);
            bus.RegisterReceiver(receiver);
            var udpRx = new UdpMulticastReceiver(config.MulticastIp, config.Port, decoder, receiver);
            receiverTasks.Add(udpRx.StartAsync(cts.Token));
        }

        Console.WriteLine("ARINC 429 Multicast Simulation Started. Press Ctrl+C to stop.");
        await Task.WhenAll(transmitterTasks.Concat(receiverTasks));


    }
}
