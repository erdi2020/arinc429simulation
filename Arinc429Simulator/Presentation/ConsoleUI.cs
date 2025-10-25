using Core.Interfaces;
using Core.Models;

namespace Presentation
{
    public class ConsoleUI
    {
        private readonly IEncoder _encoder;
        private readonly IDecoder _decoder;

        public ConsoleUI(IEncoder encoder, IDecoder decoder)
        {
            _encoder = encoder;
            _decoder = decoder;
        }

        public void Run()
        {
            Console.WriteLine("ARINC 429 Simulator");
            Console.WriteLine("-------------------");

            while (true)
            {
                Console.WriteLine("\nEnter Label (hex): ");
                byte label = Convert.ToByte(Console.ReadLine(), 16);

                Console.WriteLine("Enter SDI (0–3): ");
                byte sdi = byte.Parse(Console.ReadLine());

                Console.WriteLine("Enter Data (int): ");
                int data = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter SSM (0–3): ");
                byte ssm = byte.Parse(Console.ReadLine());

                Console.WriteLine("Enter Parity (true/false): ");
                bool parity = bool.Parse(Console.ReadLine());

                var word = new ArincWord { Label = label, SDI = sdi, Data = data, SSM = ssm, Parity = parity };
                uint encoded = _encoder.Encode(word);

                Console.WriteLine($"\nEncoded Word: 0x{encoded:X8}");

                var decoded = _decoder.Decode(encoded);
                Console.WriteLine($"Decoded Word: {decoded}");
            }
        }
    }
}
