using System;
using System.Collections.Generic;

namespace AutoCaT.Process
{
    public class TurntableAdapterRegistry
    {
        private readonly Dictionary<string, ITurntableActionAdapter> _adapters =
            new Dictionary<string, ITurntableActionAdapter>(StringComparer.OrdinalIgnoreCase);

        public TurntableAdapterRegistry(IEnumerable<ITurntableActionAdapter> adapters = null)
        {
            Register(new JiujiangTurntableActionAdapter());
            Register(new GwsTurntableActionAdapter());

            if (adapters == null)
            {
                return;
            }

            foreach (ITurntableActionAdapter adapter in adapters)
            {
                Register(adapter);
            }
        }

        public void Register(ITurntableActionAdapter adapter)
        {
            if (adapter == null || string.IsNullOrWhiteSpace(adapter.Model))
            {
                return;
            }

            _adapters[adapter.Model] = adapter;
        }

        public ITurntableActionAdapter Resolve(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                return null;
            }

            return _adapters.TryGetValue(model, out ITurntableActionAdapter adapter) ? adapter : null;
        }
    }
}
