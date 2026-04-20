using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface ITurntableActionAdapter
    {
        string Model { get; }
        TurntableCapability Capability { get; }
        Task ExecuteAsync(ITurntableController controller, TurntableActionItem action, CancellationToken cancellationToken);
    }
}
