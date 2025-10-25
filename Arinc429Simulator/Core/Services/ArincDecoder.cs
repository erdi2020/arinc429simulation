using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
    public class ArincDecoder : IDecoder
    {
        public ArincWord Decode(uint rawWord)
        {
            var word = new ArincWord
            {
                Label = (byte)((rawWord >> 24) & 0xFF),
                SDI = (byte)((rawWord >> 22) & 0x03),
                Data = (int)((rawWord >> 3) & 0x1FFFFF),
                SSM = (byte)((rawWord >> 1) & 0x03),
                Parity = (rawWord & 0x1) == 1
            };

            return word;
        }
    }
}
