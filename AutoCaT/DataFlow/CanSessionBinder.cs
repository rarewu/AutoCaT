using System;
using System.Collections.Generic;

namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 统一管理 DataFlowCoordinator 与 UI 事件绑定，避免重复订阅/漏解绑。
    /// </summary>
    public class CanSessionBinder
    {
        private readonly EventHandler<List<IMURealtimeData>> _onUiDataReady;
        private readonly EventHandler<List<IMUStatusInfo>> _onUiStatusReady;

        public DataFlowCoordinator CurrentCoordinator { get; private set; }

        public CanSessionBinder(
            EventHandler<List<IMURealtimeData>> onUiDataReady,
            EventHandler<List<IMUStatusInfo>> onUiStatusReady)
        {
            _onUiDataReady = onUiDataReady ?? throw new ArgumentNullException(nameof(onUiDataReady));
            _onUiStatusReady = onUiStatusReady ?? throw new ArgumentNullException(nameof(onUiStatusReady));
        }

        public void Bind(DataFlowCoordinator coordinator)
        {
            if (ReferenceEquals(CurrentCoordinator, coordinator))
            {
                return;
            }

            Unbind();
            CurrentCoordinator = coordinator;
            if (CurrentCoordinator == null)
            {
                return;
            }

            CurrentCoordinator.UiDataReady += _onUiDataReady;
            CurrentCoordinator.UiStatusReady += _onUiStatusReady;
        }

        public void Unbind()
        {
            if (CurrentCoordinator == null)
            {
                return;
            }

            CurrentCoordinator.UiDataReady -= _onUiDataReady;
            CurrentCoordinator.UiStatusReady -= _onUiStatusReady;
            CurrentCoordinator = null;
        }
    }
}
