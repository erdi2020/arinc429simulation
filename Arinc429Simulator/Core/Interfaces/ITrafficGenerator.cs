using System.Threading;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ITrafficGenerator
    {
        Task StartAsync(CancellationToken cancellationToken);
    }
}
