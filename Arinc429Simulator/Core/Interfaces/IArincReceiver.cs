using System;

namespace Core.Interfaces
{
    public interface IArincReceiver
    {
        string Name { get; }
        void Receive(string sender, uint word);
    }
}
