using Core.Interfaces;
using System.Collections.Generic;
using Microsoft.AspNetCore.SignalR.Client;

namespace Infrastructure
{
    public class ArincBus
    {
        private readonly List<IArincDevice> _devices = new();
        private readonly List<IArincReceiver> _receivers = new();

        public void RegisterDevice(IArincDevice device) => _devices.Add(device);
        public void RegisterReceiver(IArincReceiver receiver) => _receivers.Add(receiver);

        public async Task Transmit(string sender, uint word)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {sender} TX: 0x{word:X8}");

            foreach (var receiver in _receivers)
            {
                receiver.Receive(sender, word);
            }


        }
    }
}

