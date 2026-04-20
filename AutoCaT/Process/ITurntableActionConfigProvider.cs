using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface ITurntableActionConfigProvider
    {
        Task<TurntableActionConfig> LoadAsync(ProcessKey processKey);
    }
}
