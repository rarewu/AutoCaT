using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCaT.Commands;
using AutoCaT.Communications;
using AutoCaT.Protocols;

namespace AutoCaT
{
    public partial class FormCommand : Form
    {
        private readonly IAppServices _services;
        private readonly ICommandDispatcher _dispatcher;

        public FormCommand() : this(AppServicesProvider.Current)
        {
        }

        public FormCommand(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _dispatcher = new CommandDispatcher(_services);
            InitializeComponent();

            if (!IsInDesignMode())
            {
                LoadProtocols();
                LoadTransports();
            }
        }

        private static bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        private void ExecuteBatchCommand(ProductBatchCommand command, string displayName)
        {
            try
            {
                ProtocolManager protocolManager = _services.ProtocolManager;
                string protocolName = GetSelectedProtocol(protocolManager);
                TransportKind transport = GetSelectedTransport();
                var options = new ProductCommandBuildOptions
                {
                    CanId = ParseCanId(),
                    SwitchFrameType = "CF"
                };

                Log($"开始{displayName}，协议={protocolName}，通信={transport}");
                CommandDispatchResult result = _dispatcher.Dispatch(
                    transport,
                    protocolName,
                    command,
                    options,
                    Log);
                Log($"{displayName}完成，成功={result.SuccessCount}，失败={result.FailureCount}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "命令发送失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log($"错误: {ex.Message}");
            }
        }

        private void LoadProtocols()
        {
            var protocolManager = _services.ProtocolManager;
            if (protocolManager == null)
            {
                return;
            }

            var protocolNames = protocolManager.GetAllProtocolNames();
            cob_Protocol.Items.Clear();
            foreach (string protocolName in protocolNames)
            {
                cob_Protocol.Items.Add(protocolName);
            }

            string defaultProtocol = protocolManager.GetDeviceProtocol(0);
            if (!string.IsNullOrWhiteSpace(defaultProtocol) && cob_Protocol.Items.Contains(defaultProtocol))
            {
                cob_Protocol.SelectedItem = defaultProtocol;
            }
            else if (cob_Protocol.Items.Count > 0)
            {
                cob_Protocol.SelectedIndex = 0;
            }
        }

        private string GetSelectedProtocol(ProtocolManager protocolManager)
        {
            string protocolName = cob_Protocol?.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(protocolName))
            {
                protocolName = protocolManager?.GetDeviceProtocol(0);
            }

            if (string.IsNullOrWhiteSpace(protocolName))
            {
                throw new InvalidOperationException("未选择产品协议，请先选择协议。");
            }

            return protocolName;
        }

        private void LoadTransports()
        {
            cob_Transport.Items.Clear();
            foreach (ITransportChannel channel in _services.TransportRegistry.GetAllChannels())
            {
                cob_Transport.Items.Add(channel.Kind);
            }

            if (cob_Transport.Items.Count > 0)
            {
                cob_Transport.SelectedIndex = 0;
            }
        }

        private TransportKind GetSelectedTransport()
        {
            if (cob_Transport.SelectedItem is TransportKind kind)
            {
                return kind;
            }

            if (Enum.TryParse(Convert.ToString(cob_Transport.SelectedItem), out TransportKind parsed))
            {
                return parsed;
            }

            return TransportKind.Can;
        }

        private uint ParseCanId()
        {
            return 0x400;
        }

        private void Log(string message)
        {
            txt_Log.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
        }

        private void btnReadSn_Click(object sender, EventArgs e)
        {
            ExecuteBatchCommand(ProductBatchCommand.ReadSn, "批量读SN");
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            ExecuteBatchCommand(ProductBatchCommand.SaveConfig, "批量保存配置");
        }

        private void btnSwitchFrame_Click(object sender, EventArgs e)
        {
            ExecuteBatchCommand(ProductBatchCommand.SwitchFrame, "批量切帧");
        }
    }
}
