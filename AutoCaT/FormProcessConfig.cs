using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoCaT.Process;

namespace AutoCaT
{
    public partial class FormProcessConfig : Form
    {
        private readonly IProcessSelectionConfigProvider _configProvider;
        private readonly Func<ProcessSelectionConfig, Task> _startHandler;
        private readonly Action<ProcessSelectionConfig> _configSavedHandler;
        private readonly IProcessConfigPermissionService _permissionService;
        private readonly Dictionary<ProcessKey, ProcessSelectionItem> _itemMap = new Dictionary<ProcessKey, ProcessSelectionItem>();
        private bool _updatingUi;
        private bool _canEdit;

        public FormProcessConfig(
            IProcessSelectionConfigProvider configProvider,
            Func<ProcessSelectionConfig, Task> startHandler,
            Action<ProcessSelectionConfig> configSavedHandler = null,
            IProcessConfigPermissionService permissionService = null)
        {
            _configProvider = configProvider ?? throw new ArgumentNullException(nameof(configProvider));
            _startHandler = startHandler;
            _configSavedHandler = configSavedHandler;
            _permissionService = permissionService ?? new ProcessConfigPermissionService();
            InitializeComponent();
        }

        private void FormProcessConfig_Load(object sender, EventArgs e)
        {
            _canEdit = _permissionService.CanEditProcessConfig();
            ApplyEditPermission();
            ReloadConfig();
        }

        private void ApplyEditPermission()
        {
            clbProcesses.Enabled = _canEdit;
            dgvDurations.ReadOnly = !_canEdit;
            cmbProcessDevice.Enabled = _canEdit;
            chkChamber.Enabled = _canEdit;
            chkTurntable.Enabled = _canEdit;
            chkTurntableChamber.Enabled = _canEdit;
            chkPower.Enabled = _canEdit;
            btnSave.Enabled = _canEdit;
            btnAddProcess.Enabled = _canEdit;
            btnEditProcess.Enabled = _canEdit;
            if (!_canEdit)
            {
                lblRule.Text = "当前账号为只读权限，仅允许查看服务器/本地缓存下发的工序配置。";
            }
        }

        public void ReloadConfig()
        {
            _updatingUi = true;
            try
            {
                clbProcesses.Items.Clear();
                _itemMap.Clear();

                ProcessSelectionConfig config = _configProvider.Load();
                config.Normalize();

                foreach (ProcessProfile profile in ProcessProfileCatalog.GetAll())
                {
                    clbProcesses.Items.Add(profile.DisplayName, false);
                }

                foreach (ProcessSelectionItem item in config.SelectedProcesses)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    _itemMap[item.Key] = item;
                    ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
                    if (profile == null)
                    {
                        continue;
                    }

                    int index = IndexByDisplayName(profile.DisplayName);
                    if (index >= 0)
                    {
                        clbProcesses.SetItemChecked(index, true);
                    }
                }
            }
            finally
            {
                _updatingUi = false;
            }

            RefreshDurationGrid();
            RefreshProcessDeviceCombo();
        }

        private int IndexByDisplayName(string displayName)
        {
            for (int i = 0; i < clbProcesses.Items.Count; i++)
            {
                if (string.Equals(Convert.ToString(clbProcesses.Items[i]), displayName, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private void clbProcesses_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_updatingUi)
            {
                return;
            }

            List<ProcessKey> proposed = BuildProposedSelection(e.Index, e.NewValue == CheckState.Checked);
            if (proposed.Count > 2)
            {
                e.NewValue = CheckState.Unchecked;
                MessageBox.Show("最多只能选择2个工序。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (proposed.Count == 2 &&
                !(proposed[0] == ProcessKey.TurntableCalibration && proposed[1] == ProcessKey.TurntableTest))
            {
                e.NewValue = CheckState.Unchecked;
                MessageBox.Show("多选仅支持：转台标定 + 转台测试。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BeginInvoke(new Action(() =>
            {
                RefreshDurationGrid();
                RefreshProcessDeviceCombo();
            }));
        }

        private List<ProcessKey> BuildProposedSelection(int changingIndex, bool toChecked)
        {
            var selected = new List<ProcessKey>();
            for (int i = 0; i < clbProcesses.Items.Count; i++)
            {
                bool isChecked = clbProcesses.GetItemChecked(i);
                if (i == changingIndex)
                {
                    isChecked = toChecked;
                }

                if (!isChecked)
                {
                    continue;
                }

                ProcessKey key = ResolveKeyByDisplayName(Convert.ToString(clbProcesses.Items[i]));
                selected.Add(key);
            }

            return selected;
        }

        private static ProcessKey ResolveKeyByDisplayName(string displayName)
        {
            foreach (ProcessProfile profile in ProcessProfileCatalog.GetAll())
            {
                if (string.Equals(profile.DisplayName, displayName, StringComparison.Ordinal))
                {
                    return profile.Key;
                }
            }

            return ProcessKey.StaticTest;
        }

        private void RefreshDurationGrid()
        {
            dgvDurations.Rows.Clear();
            foreach (ProcessKey key in GetSelectedProcessKeys())
            {
                ProcessProfile profile = ProcessProfileCatalog.Get(key);
                if (profile == null)
                {
                    continue;
                }

                int duration = GetOrCreateSelectionItem(key).DurationSeconds;
                bool editable = profile.TimeMode == ProcessTimeMode.Countdown;
                int row = dgvDurations.Rows.Add(
                    profile.DisplayName,
                    profile.TimeMode == ProcessTimeMode.Countdown ? "倒计时" : "正计时",
                    editable ? duration.ToString(CultureInfo.InvariantCulture) : "-");
                dgvDurations.Rows[row].Cells["colDuration"].ReadOnly = !editable;
                dgvDurations.Rows[row].Tag = key;
            }
        }

        private void RefreshProcessDeviceCombo()
        {
            string previous = Convert.ToString(cmbProcessDevice.SelectedItem);
            cmbProcessDevice.Items.Clear();
            foreach (ProcessKey key in GetSelectedProcessKeys())
            {
                ProcessProfile profile = ProcessProfileCatalog.Get(key);
                if (profile != null)
                {
                    cmbProcessDevice.Items.Add(profile.DisplayName);
                }
            }

            if (cmbProcessDevice.Items.Count == 0)
            {
                ApplyDeviceEditor(null);
                return;
            }

            int index = cmbProcessDevice.Items.IndexOf(previous);
            cmbProcessDevice.SelectedIndex = index >= 0 ? index : 0;
        }

        private List<ProcessKey> GetSelectedProcessKeys()
        {
            var result = new List<ProcessKey>();
            for (int i = 0; i < clbProcesses.Items.Count; i++)
            {
                if (!clbProcesses.GetItemChecked(i))
                {
                    continue;
                }

                result.Add(ResolveKeyByDisplayName(Convert.ToString(clbProcesses.Items[i])));
            }

            return result;
        }

        private ProcessSelectionItem GetOrCreateSelectionItem(ProcessKey key)
        {
            if (_itemMap.TryGetValue(key, out ProcessSelectionItem item))
            {
                return item;
            }

            ProcessProfile profile = ProcessProfileCatalog.Get(key);
            item = new ProcessSelectionItem
            {
                Key = key,
                DurationSeconds = profile?.CapturePolicy?.DurationSeconds ?? 600,
                DeviceConfigs = profile?.RequiredDevices
                    ?.Select(d => new ProcessDeviceConfig { DeviceType = d, Enabled = true })
                    .ToList() ?? new List<ProcessDeviceConfig>()
            };

            _itemMap[key] = item;
            return item;
        }

        private void cmbProcessDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            string displayName = Convert.ToString(cmbProcessDevice.SelectedItem);
            if (string.IsNullOrWhiteSpace(displayName))
            {
                ApplyDeviceEditor(null);
                return;
            }

            ProcessKey key = ResolveKeyByDisplayName(displayName);
            ApplyDeviceEditor(GetOrCreateSelectionItem(key));
        }

        private void ApplyDeviceEditor(ProcessSelectionItem item)
        {
            _updatingUi = true;
            try
            {
                if (item == null)
                {
                    SetDeviceControlState(chkChamber, false, false);
                    SetDeviceControlState(chkTurntable, false, false);
                    SetDeviceControlState(chkTurntableChamber, false, false);
                    SetDeviceControlState(chkPower, false, false);
                    return;
                }

                ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
                HashSet<ExternalDeviceType> required = new HashSet<ExternalDeviceType>(profile?.RequiredDevices ?? new List<ExternalDeviceType>());

                SetDeviceControlState(chkChamber, required.Contains(ExternalDeviceType.Chamber), IsDeviceEnabled(item, ExternalDeviceType.Chamber));
                SetDeviceControlState(chkTurntable, required.Contains(ExternalDeviceType.Turntable), IsDeviceEnabled(item, ExternalDeviceType.Turntable));
                SetDeviceControlState(chkTurntableChamber, required.Contains(ExternalDeviceType.TurntableChamber), IsDeviceEnabled(item, ExternalDeviceType.TurntableChamber));
                SetDeviceControlState(chkPower, required.Contains(ExternalDeviceType.Power), IsDeviceEnabled(item, ExternalDeviceType.Power));
            }
            finally
            {
                _updatingUi = false;
            }
        }

        private static bool IsDeviceEnabled(ProcessSelectionItem item, ExternalDeviceType type)
        {
            ProcessDeviceConfig cfg = item.DeviceConfigs?.FirstOrDefault(d => d.DeviceType == type);
            return cfg == null || cfg.Enabled;
        }

        private static void SetDeviceControlState(CheckBox checkBox, bool visible, bool enabled)
        {
            checkBox.Visible = visible;
            checkBox.Checked = visible && enabled;
        }

        private void DeviceCheck_Changed(object sender, EventArgs e)
        {
            if (_updatingUi)
            {
                return;
            }

            string displayName = Convert.ToString(cmbProcessDevice.SelectedItem);
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return;
            }

            ProcessKey key = ResolveKeyByDisplayName(displayName);
            ProcessSelectionItem item = GetOrCreateSelectionItem(key);
            UpdateDevice(item, ExternalDeviceType.Chamber, chkChamber.Checked, chkChamber.Visible);
            UpdateDevice(item, ExternalDeviceType.Turntable, chkTurntable.Checked, chkTurntable.Visible);
            UpdateDevice(item, ExternalDeviceType.TurntableChamber, chkTurntableChamber.Checked, chkTurntableChamber.Visible);
            UpdateDevice(item, ExternalDeviceType.Power, chkPower.Checked, chkPower.Visible);
        }

        private static void UpdateDevice(ProcessSelectionItem item, ExternalDeviceType deviceType, bool enabled, bool visible)
        {
            if (!visible)
            {
                return;
            }

            ProcessDeviceConfig cfg = item.DeviceConfigs.FirstOrDefault(d => d.DeviceType == deviceType);
            if (cfg == null)
            {
                cfg = new ProcessDeviceConfig { DeviceType = deviceType };
                item.DeviceConfigs.Add(cfg);
            }

            cfg.Enabled = enabled;
        }

        private ProcessSelectionConfig BuildConfigFromUi()
        {
            var config = new ProcessSelectionConfig();
            List<ProcessKey> selectedKeys = GetSelectedProcessKeys();

            if (selectedKeys.Count == 2)
            {
                config.ExecutionMode = ProcessExecutionMode.Linked;
            }
            else
            {
                config.ExecutionMode = ProcessExecutionMode.Single;
            }

            // Keep the configured order for linked process.
            if (selectedKeys.Contains(ProcessKey.TurntableCalibration) && selectedKeys.Contains(ProcessKey.TurntableTest))
            {
                selectedKeys = new List<ProcessKey>
                {
                    ProcessKey.TurntableCalibration,
                    ProcessKey.TurntableTest
                };
            }

            // Read duration grid values.
            var durationMap = new Dictionary<ProcessKey, int>();
            foreach (DataGridViewRow row in dgvDurations.Rows)
            {
                if (!(row.Tag is ProcessKey key))
                {
                    continue;
                }

                ProcessProfile profile = ProcessProfileCatalog.Get(key);
                int duration = profile?.CapturePolicy?.DurationSeconds ?? 600;
                if (profile != null && profile.TimeMode == ProcessTimeMode.Countdown)
                {
                    string text = Convert.ToString(row.Cells["colDuration"].Value)?.Trim();
                    if (!int.TryParse(text, out duration) || duration <= 0)
                    {
                        throw new InvalidOperationException($"{profile.DisplayName} 时长必须为大于0的整数秒。");
                    }
                }

                durationMap[key] = duration;
            }

            foreach (ProcessKey key in selectedKeys)
            {
                ProcessSelectionItem source = GetOrCreateSelectionItem(key);
                config.SelectedProcesses.Add(new ProcessSelectionItem
                {
                    Key = key,
                    DurationSeconds = durationMap.TryGetValue(key, out int duration) ? duration : source.DurationSeconds,
                    DeviceConfigs = (source.DeviceConfigs ?? new List<ProcessDeviceConfig>())
                        .Select(d => new ProcessDeviceConfig { DeviceType = d.DeviceType, Enabled = d.Enabled })
                        .ToList()
                });
            }

            config.LastUpdated = DateTime.Now;
            config.Normalize();
            return config;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessSelectionConfig config = BuildConfigFromUi();
                if (!config.Validate(out string error))
                {
                    MessageBox.Show(error, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _configProvider.Save(config);
                _configSavedHandler?.Invoke(config);
                MessageBox.Show("工序配置已保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessSelectionConfig config = BuildConfigFromUi();
                if (!config.Validate(out string error))
                {
                    MessageBox.Show(error, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _configProvider.Save(config);
                _configSavedHandler?.Invoke(config);
                if (_startHandler != null)
                {
                    await _startHandler(config);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddProcess_Click(object sender, EventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            ProcessProfile profile = PromptProcessProfile(null);
            if (profile == null)
            {
                return;
            }

            SaveCustomDefinition(profile);
            ReloadConfig();
        }

        private void btnEditProcess_Click(object sender, EventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            string selectedName = Convert.ToString(clbProcesses.SelectedItem);
            if (string.IsNullOrWhiteSpace(selectedName))
            {
                MessageBox.Show("请先选择要修改的工序。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ProcessProfile target = ProcessProfileCatalog.GetAll()
                .FirstOrDefault(p => string.Equals(p.DisplayName, selectedName, StringComparison.Ordinal));
            if (target == null)
            {
                return;
            }

            ProcessProfile updated = PromptProcessProfile(target);
            if (updated == null)
            {
                return;
            }

            SaveCustomDefinition(updated);
            ReloadConfig();
        }

        private void SaveCustomDefinition(ProcessProfile profile)
        {
            LocalFirstProcessSelectionConfigProvider localProvider = _configProvider as LocalFirstProcessSelectionConfigProvider;
            if (localProvider == null)
            {
                MessageBox.Show("当前配置提供者不支持本地新增工序定义。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<ProcessProfile> custom = localProvider.LoadCustomDefinitions().ToList();
            int idx = custom.FindIndex(p => p.Key == profile.Key);
            if (idx >= 0)
            {
                custom[idx] = profile;
            }
            else
            {
                custom.Add(profile);
            }

            localProvider.SaveCustomDefinitions(custom);
        }

        private static ProcessProfile PromptProcessProfile(ProcessProfile source)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = source == null ? "新增工序定义" : "编辑工序定义";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.Width = 420;
                dialog.Height = 300;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label lblName = new Label { Left = 20, Top = 20, Width = 120, Text = "工序名称" };
                TextBox txtName = new TextBox { Left = 150, Top = 16, Width = 220, Text = source?.DisplayName ?? string.Empty };

                Label lblDuration = new Label { Left = 20, Top = 60, Width = 120, Text = "默认时长(秒)" };
                TextBox txtDuration = new TextBox
                {
                    Left = 150,
                    Top = 56,
                    Width = 220,
                    Text = (source?.CapturePolicy?.DurationSeconds ?? 600).ToString(CultureInfo.InvariantCulture)
                };

                Label lblTimeMode = new Label { Left = 20, Top = 100, Width = 120, Text = "计时模式" };
                ComboBox cmbTimeMode = new ComboBox
                {
                    Left = 150,
                    Top = 96,
                    Width = 220,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbTimeMode.Items.Add("Countdown");
                cmbTimeMode.Items.Add("Countup");
                cmbTimeMode.SelectedItem = (source?.TimeMode ?? ProcessTimeMode.Countdown) == ProcessTimeMode.Countdown
                    ? "Countdown"
                    : "Countup";

                CheckBox chkAllowLink = new CheckBox
                {
                    Left = 150,
                    Top = 136,
                    Width = 220,
                    Text = "允许作为联动前置工序",
                    Checked = source?.AllowLinkedNext ?? false
                };

                Button btnOk = new Button { Left = 210, Top = 190, Width = 75, Text = "确定", DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Left = 295, Top = 190, Width = 75, Text = "取消", DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(lblName);
                dialog.Controls.Add(txtName);
                dialog.Controls.Add(lblDuration);
                dialog.Controls.Add(txtDuration);
                dialog.Controls.Add(lblTimeMode);
                dialog.Controls.Add(cmbTimeMode);
                dialog.Controls.Add(chkAllowLink);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return null;
                }

                string name = txtName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("工序名称不能为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return null;
                }

                if (!int.TryParse(txtDuration.Text.Trim(), out int duration) || duration <= 0)
                {
                    MessageBox.Show("默认时长需为正整数。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return null;
                }

                ProcessKey key = source?.Key ?? NextCustomProcessKey();
                return new ProcessProfile
                {
                    Key = key,
                    DisplayName = name,
                    TimeMode = string.Equals(Convert.ToString(cmbTimeMode.SelectedItem), "Countup", StringComparison.Ordinal)
                        ? ProcessTimeMode.Countup
                        : ProcessTimeMode.Countdown,
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = duration },
                    RequiredDevices = source?.RequiredDevices?.ToList() ?? new List<ExternalDeviceType>(),
                    VisibleWidgetKeys = source?.VisibleWidgetKeys?.ToList() ?? new List<string> { "CaptureCountdown" },
                    AllowLinkedNext = chkAllowLink.Checked,
                    IsBuiltIn = false
                };
            }
        }

        private static ProcessKey NextCustomProcessKey()
        {
            int max = ProcessProfileCatalog.GetAll().Select(p => (int)p.Key).DefaultIfEmpty(0).Max();
            return (ProcessKey)(max + 1);
        }
    }
}
