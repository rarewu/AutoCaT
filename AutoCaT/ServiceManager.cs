using System;
using AutoCaT.Communications;
using AutoCaT.DataFlow;
using AutoCaT.Protocols;

namespace AutoCaT
{
    public class ServiceManager : IAppServices, IDisposable
    {
        private static ServiceManager _instance;
        private static readonly object _lock = new object();
        private static Func<ProtocolRegistry> _protocolRegistryFactory = ProtocolRegistry.CreateDefault;
        private static Func<ProtocolDataMapperRegistry> _mapperRegistryFactory = ProtocolDataMapperRegistry.CreateDefault;

        private ICommunicator _canfdManager;
        private IMUDataRepository _repository;
        private ProtocolManager _protocolManager;
        private DataFlowCoordinator _dataCoordinator;
        private DataCaptureService _dataCaptureService;
        private TransportRegistry _transportRegistry;
        private CanTransportChannelAdapter _canTransportAdapter;
        private SerialTransportChannelStub _serialTransportStub;

        public static ServiceManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ServiceManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public static void ConfigureMapperRegistryFactory(Func<ProtocolDataMapperRegistry> mapperRegistryFactory)
        {
            if (mapperRegistryFactory == null)
            {
                throw new ArgumentNullException(nameof(mapperRegistryFactory));
            }

            lock (_lock)
            {
                if (_instance != null)
                {
                    throw new InvalidOperationException("ServiceManager 已初始化，无法在运行时修改 mapper 注册配置。");
                }

                _mapperRegistryFactory = mapperRegistryFactory;
            }
        }

        public static void ConfigureProtocolRegistryFactory(Func<ProtocolRegistry> protocolRegistryFactory)
        {
            if (protocolRegistryFactory == null)
            {
                throw new ArgumentNullException(nameof(protocolRegistryFactory));
            }

            lock (_lock)
            {
                if (_instance != null)
                {
                    throw new InvalidOperationException("ServiceManager 已初始化，无法在运行时修改协议注册配置。");
                }

                _protocolRegistryFactory = protocolRegistryFactory;
            }
        }

        public ICommunicator CanfdManager => _canfdManager;
        public TransportRegistry TransportRegistry => _transportRegistry;
        public DataFlowCoordinator DataCoordinator => _dataCoordinator;
        public ProtocolManager ProtocolManager => _protocolManager;
        public IMUDataRepository Repository => _repository;
        public DataCaptureService DataCaptureService => _dataCaptureService;

        private ServiceManager()
        {
            InitializeServices();
        }

        private void InitializeServices()
        {
            _canfdManager = new CanFDCommunicator();
            _transportRegistry = new TransportRegistry();
            _canTransportAdapter = new CanTransportChannelAdapter(_canfdManager);
            _serialTransportStub = new SerialTransportChannelStub();
            _transportRegistry.Register(_canTransportAdapter);
            _transportRegistry.Register(_serialTransportStub);
            _repository = new IMUDataRepository();
            var protocolRegistry = _protocolRegistryFactory?.Invoke() ?? ProtocolRegistry.CreateDefault();
            _protocolManager = new ProtocolManager(protocolRegistry.GetAll());
            var mapperRegistry = _mapperRegistryFactory?.Invoke() ?? ProtocolDataMapperRegistry.CreateDefault();
            _dataCoordinator = new DataFlowCoordinator(_canfdManager, _protocolManager, _repository, mapperRegistry.GetAll());
            _dataCaptureService = new DataCaptureService(_dataCoordinator);
        }

        public void Dispose()
        {
            _dataCaptureService?.Dispose();
            _dataCoordinator?.Dispose();
            _canfdManager?.Dispose();
            _transportRegistry?.Dispose();
        }

        public void ResetServices()
        {
            Dispose();
            InitializeServices();
        }

        public void OverrideCanfdManager(ICommunicator newManager)
        {
            if (_canfdManager != null && _canfdManager != newManager)
            {
                _canfdManager.Dispose();
            }
            _canfdManager = newManager;
            _canTransportAdapter?.SetCommunicator(_canfdManager);
            _transportRegistry?.NotifyChannelsChanged();

            if (_dataCoordinator != null)
            {
                _dataCoordinator.UpdateCommunicator(_canfdManager);
            }
        }
    }
}
