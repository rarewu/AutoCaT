using System;

namespace AutoCaT.Process
{
    public interface IProcessConfigPermissionService
    {
        bool CanEditProcessConfig();
    }

    public class ProcessConfigPermissionService : IProcessConfigPermissionService
    {
        private readonly Func<string> _roleProvider;

        public ProcessConfigPermissionService(Func<string> roleProvider = null)
        {
            _roleProvider = roleProvider ?? (() => "Engineer");
        }

        public bool CanEditProcessConfig()
        {
            string role = (_roleProvider() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            return role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("Engineer", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("PE", StringComparison.OrdinalIgnoreCase);
        }
    }
}
