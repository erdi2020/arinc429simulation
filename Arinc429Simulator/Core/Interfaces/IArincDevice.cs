namespace Core.Interfaces
{
    public interface IArincDevice
    {
        string Name { get; }
        Task StartAsync(CancellationToken token);
    }
}