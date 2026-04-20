using AutoCaT.Communications;
using AutoCaT.DataFlow;
using AutoCaT.Protocols;

namespace AutoCaT
{
    /// <summary>
    /// 应用服务访问抽象，避免窗体直接依赖全局单例实现。
    /// </summary>
    public interface IAppServices
    {
        ICommunicator CanfdManager { get; }
        TransportRegistry TransportRegistry { get; }

        DataFlowCoordinator DataCoordinator { get; }

        ProtocolManager ProtocolManager { get; }

        IMUDataRepository Repository { get; }

        DataCaptureService DataCaptureService { get; }

        void ResetServices();

        void OverrideCanfdManager(ICommunicator newManager);
    }
}
