using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class ArincReceiver : IArincReceiver
    {
        public string Name { get; }
        private readonly IDecoder _decoder;
        private readonly byte _filterLabel;

        public ArincReceiver(string name, IDecoder decoder, byte filterLabel)
        {
            Name = name;
            _decoder = decoder;
            _filterLabel = filterLabel;
        }

        public void Receive(string sender, uint word)
        {
            var decoded = _decoder.Decode(word);

            if (decoded.Label == _filterLabel)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {Name} RX from {sender}: {decoded}");
            }
        }
    }
}
