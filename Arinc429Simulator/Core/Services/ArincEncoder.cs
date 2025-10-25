using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class ArincEncoder : IEncoder
    {
        public uint Encode(ArincWord word)
        {
            uint result = 0;
            result |= (uint)(word.Label & 0xFF) << 24;
            result |= (uint)(word.SDI & 0x03) << 22;
            result |= (uint)(word.Data & 0x1FFFFF) << 3;
            result |= (uint)(word.SSM & 0x03) << 1;

            // Simple even parity (for illustration)
            int bitCount = CountBits(result);
            if (word.Parity ^ (bitCount % 2 == 0))
                result |= 0x1;

            return result;
        }

        private int CountBits(uint value)
        {
            int count = 0;
            while (value != 0)
            {
                count += (int)(value & 1);
                value >>= 1;
            }
            return count;
        }
    }
}
