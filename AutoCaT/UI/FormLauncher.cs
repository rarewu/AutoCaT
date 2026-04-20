using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoCaT.Power;
using AutoCaT.Process;

namespace AutoCaT.UI
{
    /// <summary>
    /// 统一管理主界面子窗体的创建、复用与关闭。
    /// </summary>
    public class FormLauncher
    {
        private readonly IAppServices _services;
        private FormCan _formCan;
        private FormTurntable _formTurntable;
        private FormImuGrid _formImuGrid;
        private FormCommand _formCommand;
        private FormSerial _formSerial;
        private FormPower _formPowerControl;
        private FormProcessConfig _formProcessConfig;
        private readonly IPowerControlService _powerControlService;
        private readonly IProcessConfigPermissionService _processConfigPermissionService;

        public FormLauncher(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _powerControlService = AppCompositionRoot.CreatePowerControlService();
            _processConfigPermissionService = new ProcessConfigPermissionService();
        }

        public FormTurntable CurrentTurntableForm => _formTurntable;

        /// <param name="onClosed">可选；关闭设置窗时调用。勿在此处 Unbind 主界面与 DataCoordinator，否则设备/模拟仍在发数时主界面会停止刷新。</param>
        public void ShowCanSettings(Form owner, Action<FormCan> onReady, Action onClosed = null)
        {
            if (_formCan == null || _formCan.IsDisposed)
            {
                _formCan = new FormCan(_services);
                _formCan.FormClosed += (_, __) =>
                {
                    onClosed?.Invoke();
                    _formCan = null;
                };
            }

            onReady?.Invoke(_formCan);
            _formCan.Show(owner);
        }

        public void ShowTurntableSettings(Form owner)
        {
            if (_formTurntable == null || _formTurntable.IsDisposed)
            {
                _formTurntable = new FormTurntable();
                _formTurntable.FormClosed += (_, __) => { _formTurntable = null; };
            }

            _formTurntable.Show(owner);
        }

        public void ShowSerialSettings(Form owner)
        {
            if (_formSerial == null || _formSerial.IsDisposed)
            {
                _formSerial = new FormSerial(_services);
                _formSerial.FormClosed += (_, __) => { _formSerial = null; };
            }

            _formSerial.Show(owner);
            _formSerial.BringToFront();
            _formSerial.Activate();
        }

        public bool ShowFixtureSettingsDialog(Form owner)
        {
            if (_formImuGrid == null || _formImuGrid.IsDisposed)
            {
                _formImuGrid = new FormImuGrid();
                _formImuGrid.FormClosed += (_, __) => { _formImuGrid = null; };
            }

            return _formImuGrid.ShowDialog(owner) == DialogResult.OK;
        }

        public void ShowProductCommand(Form owner)
        {
            if (_formCommand == null || _formCommand.IsDisposed)
            {
                _formCommand = new FormCommand(_services);
                _formCommand.FormClosed += (_, __) => { _formCommand = null; };
            }

            _formCommand.Show(owner);
            _formCommand.BringToFront();
            _formCommand.Activate();
        }

        public void ShowPowerControl(Form owner)
        {
            if (_formPowerControl == null || _formPowerControl.IsDisposed)
            {
                _formPowerControl = new FormPower(_powerControlService);
                _formPowerControl.FormClosed += (_, __) => { _formPowerControl = null; };
            }

            _formPowerControl.Show(owner);
            _formPowerControl.BringToFront();
            _formPowerControl.Activate();
        }

        public void ShowProcessConfig(
            Form owner,
            IProcessSelectionConfigProvider configProvider,
            Func<ProcessSelectionConfig, Task> startHandler,
            Action<ProcessSelectionConfig> configSavedHandler = null)
        {
            if (_formProcessConfig == null || _formProcessConfig.IsDisposed)
            {
                _formProcessConfig = new FormProcessConfig(configProvider, startHandler, configSavedHandler, _processConfigPermissionService);
                _formProcessConfig.FormClosed += (_, __) => { _formProcessConfig = null; };
            }
            else
            {
                _formProcessConfig.ReloadConfig();
            }

            _formProcessConfig.Show(owner);
            _formProcessConfig.BringToFront();
            _formProcessConfig.Activate();
        }

        public void CloseOpenForms()
        {
            if (_formCommand != null && !_formCommand.IsDisposed)
            {
                _formCommand.Close();
            }

            if (_formCan != null && !_formCan.IsDisposed)
            {
                _formCan.Close();
            }

            if (_formPowerControl != null && !_formPowerControl.IsDisposed)
            {
                _formPowerControl.Close();
            }

            if (_formSerial != null && !_formSerial.IsDisposed)
            {
                _formSerial.Close();
            }

            if (_formProcessConfig != null && !_formProcessConfig.IsDisposed)
            {
                _formProcessConfig.Close();
            }

            if (_formTurntable != null && !_formTurntable.IsDisposed)
            {
                _formTurntable.Close();
            }
        }
    }
}
