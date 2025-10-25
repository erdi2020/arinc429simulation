using Core.Models;

namespace Core.Interfaces
{
    public interface IDecoder
    {
        ArincWord Decode(uint rawWord);
    }
}
