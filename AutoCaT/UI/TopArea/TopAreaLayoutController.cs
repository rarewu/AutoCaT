using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea
{
    /// <summary>
    /// 管理顶部区域配置加载/保存、定时刷新和控件渲染。
    /// </summary>
    public class TopAreaLayoutController : IDisposable
    {
        private readonly TopAreaLocalConfigStore _configStore;
        private readonly BuiltInWidgetRegistry _widgetRegistry;
        private readonly Func<List<Tuple<int, GroupBox>>> _hostProvider;
        private readonly Func<TopAreaWidgetContext> _contextProvider;
        private Timer _refreshTimer;

        public TopAreaConfigRoot ConfigRoot { get; private set; }

        public TopAreaLayoutController(
            TopAreaLocalConfigStore configStore,
            BuiltInWidgetRegistry widgetRegistry,
            Func<List<Tuple<int, GroupBox>>> hostProvider,
            Func<TopAreaWidgetContext> contextProvider)
        {
            _configStore = configStore ?? throw new ArgumentNullException(nameof(configStore));
            _widgetRegistry = widgetRegistry ?? throw new ArgumentNullException(nameof(widgetRegistry));
            _hostProvider = hostProvider ?? throw new ArgumentNullException(nameof(hostProvider));
            _contextProvider = contextProvider ?? throw new ArgumentNullException(nameof(contextProvider));
        }

        public void Initialize()
        {
            ConfigRoot = _configStore.Load() ?? TopAreaConfigRoot.CreateDefault();
        }

        public void StartRefresh(int intervalMs = 1000)
        {
            StopRefresh();

            _refreshTimer = new Timer { Interval = intervalMs };
            _refreshTimer.Tick += (_, __) => Render();
            _refreshTimer.Start();
        }

        public void StopRefresh()
        {
            if (_refreshTimer == null)
            {
                return;
            }

            _refreshTimer.Stop();
            _refreshTimer.Dispose();
            _refreshTimer = null;
        }

        public bool OpenConfigDialog(IWin32Window owner, out string error)
        {
            error = null;
            try
            {
                using (var form = new FormTopAreaConfig(ConfigRoot))
                {
                    if (form.ShowDialog(owner) != DialogResult.OK)
                    {
                        return false;
                    }

                    ConfigRoot = form.ResultConfig ?? TopAreaConfigRoot.CreateDefault();
                    _configStore.Save(ConfigRoot);
                    Render();
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public void Render()
        {
            if (ConfigRoot == null)
            {
                return;
            }

            TopAreaLayoutConfig layout = ConfigRoot.Layouts
                                           .FirstOrDefault(l => string.Equals(l.ProcessName, ConfigRoot.ActiveProcessName, StringComparison.OrdinalIgnoreCase))
                                       ?? ConfigRoot.Layouts.FirstOrDefault();
            if (layout == null)
            {
                return;
            }

            List<Tuple<int, GroupBox>> hostBoxes = _hostProvider();
            TopAreaWidgetContext context = _contextProvider();
            foreach (Tuple<int, GroupBox> host in hostBoxes)
            {
                int slotIndex = host.Item1;
                GroupBox groupBox = host.Item2;
                TopAreaSlotConfig slot = layout.Slots?.FirstOrDefault(s => s.SlotIndex == slotIndex);
                if (slot == null)
                {
                    groupBox.Visible = false;
                    continue;
                }

                _widgetRegistry.Render(groupBox, slot, context);
            }
        }

        public void Dispose()
        {
            StopRefresh();
        }
    }
}
