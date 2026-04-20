using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoCaT.UI.TopArea.Controls;

namespace AutoCaT.UI.TopArea
{
    public class FormTopAreaConfig : Form
    {
        private readonly TopAreaConfigRoot _config;
        private ComboBox _cmbProcess;
        private DataGridView _dgvSlots;
        private Button _btnSave;
        private Button _btnCancel;
        private Button _btnMigrate;
        private Label _lblSchema;

        public TopAreaConfigRoot ResultConfig { get; private set; }

        public FormTopAreaConfig(TopAreaConfigRoot config)
        {
            _config = config ?? TopAreaConfigRoot.CreateDefault();
            ResultConfig = _config;

            InitializeUi();
            LoadProcessList();
            LoadSlotsForCurrentProcess();
        }

        private void InitializeUi()
        {
            Text = "顶部区域配置";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 520;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 45 };
            var lbl = new Label { Text = "工序:", AutoSize = true, Location = new Point(12, 14) };
            _cmbProcess = new ComboBox { Location = new Point(60, 10), Width = 220, DropDownStyle = ComboBoxStyle.DropDown };
            var btnAddProcess = new Button { Text = "新增工序", Location = new Point(300, 9), Width = 90 };
            btnAddProcess.Click += (_, __) => AddProcess();
            _btnMigrate = new Button { Text = "迁移到Schema v2", Location = new Point(410, 9), Width = 130 };
            _btnMigrate.Click += (_, __) => MigrateLocalConfigWithBackup();
            _lblSchema = new Label
            {
                Text = $"Schema: v{TopAreaConfigRoot.CurrentSchemaVersion}",
                AutoSize = true,
                Location = new Point(560, 14),
                ForeColor = SystemColors.GrayText
            };
            _cmbProcess.SelectedIndexChanged += (_, __) => LoadSlotsForCurrentProcess();
            topPanel.Controls.Add(lbl);
            topPanel.Controls.Add(_cmbProcess);
            topPanel.Controls.Add(btnAddProcess);
            topPanel.Controls.Add(_btnMigrate);
            topPanel.Controls.Add(_lblSchema);

            _dgvSlots = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };
            _dgvSlots.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "区域", Name = "SlotIndex", ReadOnly = true, Width = 70 });
            _dgvSlots.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "显示", Name = "Visible", Width = 60 });
            var keyCol = new DataGridViewComboBoxColumn { HeaderText = "控件类型", Name = "WidgetKey", Width = 180 };
            keyCol.DataSource = BuiltInWidgetRegistry.BuiltInWidgetKeys;
            _dgvSlots.Columns.Add(keyCol);
            _dgvSlots.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "标题", Name = "Title", Width = 150 });
            _dgvSlots.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "控件参数(分号分隔 key=value)", Name = "WidgetOptionsText", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 50 };
            _btnSave = new Button { Text = "保存并应用", Width = 110, Location = new Point(650, 10) };
            _btnCancel = new Button { Text = "取消", Width = 90, Location = new Point(770, 10) };
            _btnSave.Click += (_, __) => SaveAndClose();
            _btnCancel.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };
            bottomPanel.Controls.Add(_btnSave);
            bottomPanel.Controls.Add(_btnCancel);

            Controls.Add(_dgvSlots);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
        }

        private void LoadProcessList()
        {
            _cmbProcess.Items.Clear();
            foreach (var layout in _config.Layouts)
            {
                _cmbProcess.Items.Add(layout.ProcessName);
            }

            if (_cmbProcess.Items.Count == 0)
            {
                _config.Layouts.Add(new TopAreaLayoutConfig { ProcessName = "默认工序", Slots = CreateDefaultSlots() });
                _cmbProcess.Items.Add("默认工序");
            }

            string active = _config.ActiveProcessName;
            int idx = _cmbProcess.Items.IndexOf(active);
            _cmbProcess.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void LoadSlotsForCurrentProcess()
        {
            _dgvSlots.Rows.Clear();
            var layout = GetOrCreateCurrentLayout();
            EnsureFiveSlots(layout);

            foreach (var slot in layout.Slots.OrderBy(s => s.SlotIndex))
            {
                slot.EnsurePrimaryFields();
                _dgvSlots.Rows.Add(
                    $"区域{slot.SlotIndex + 1}",
                    slot.Visible,
                    slot.GetEffectiveWidgetKey(),
                    slot.Title,
                    TopAreaOptionHelper.ToTextOptions(slot.GetOptionMap()));
            }
        }

        private void AddProcess()
        {
            string name = _cmbProcess.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("请输入工序名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_config.Layouts.Any(l => string.Equals(l.ProcessName, name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("工序已存在", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _config.Layouts.Add(new TopAreaLayoutConfig
            {
                ProcessName = name,
                Slots = CreateDefaultSlots()
            });
            _cmbProcess.Items.Add(name);
            _cmbProcess.SelectedItem = name;
        }

        private void SaveAndClose()
        {
            var layout = GetOrCreateCurrentLayout();
            layout.ProcessName = _cmbProcess.Text?.Trim() ?? "默认工序";
            layout.Slots.Clear();
            for (int i = 0; i < _dgvSlots.Rows.Count; i++)
            {
                DataGridViewRow row = _dgvSlots.Rows[i];
                var slot = new TopAreaSlotConfig
                {
                    SlotIndex = i,
                    Visible = Convert.ToBoolean(row.Cells["Visible"].Value ?? true),
                    WidgetKey = Convert.ToString(row.Cells["WidgetKey"].Value ?? BuiltInWidgetRegistry.ProcessInfoKey),
                    Title = Convert.ToString(row.Cells["Title"].Value ?? string.Empty),
                    ContentTemplate = string.Empty
                };

                string optionsText = Convert.ToString(row.Cells["WidgetOptionsText"].Value ?? string.Empty);
                slot.SetOptionMap(TopAreaOptionHelper.ParseTextOptions(optionsText));
                slot.EnsurePrimaryFields();
                layout.Slots.Add(slot);
            }

            _config.ActiveProcessName = layout.ProcessName;
            _config.Normalize();
            ResultConfig = _config;
            DialogResult = DialogResult.OK;
            Close();
        }

        private TopAreaLayoutConfig GetOrCreateCurrentLayout()
        {
            string processName = _cmbProcess.Text?.Trim();
            if (string.IsNullOrWhiteSpace(processName))
            {
                processName = "默认工序";
                _cmbProcess.Text = processName;
            }

            var layout = _config.Layouts.FirstOrDefault(l => string.Equals(l.ProcessName, processName, StringComparison.OrdinalIgnoreCase));
            if (layout == null)
            {
                layout = new TopAreaLayoutConfig
                {
                    ProcessName = processName,
                    Slots = CreateDefaultSlots()
                };
                _config.Layouts.Add(layout);
                if (!_cmbProcess.Items.Contains(processName))
                {
                    _cmbProcess.Items.Add(processName);
                }
            }
            return layout;
        }

        private static void EnsureFiveSlots(TopAreaLayoutConfig layout)
        {
            if (layout.Slots == null)
            {
                layout.Slots = new List<TopAreaSlotConfig>();
            }

            for (int i = 0; i < 5; i++)
            {
                if (!layout.Slots.Any(s => s.SlotIndex == i))
                {
                    layout.Slots.Add(new TopAreaSlotConfig { SlotIndex = i, Title = $"区域{i + 1}" });
                }
            }
        }

        private static List<TopAreaSlotConfig> CreateDefaultSlots()
        {
            return TopAreaConfigRoot.CreateDefault().Layouts[0].Slots
                .Select(s => new TopAreaSlotConfig
                {
                    SlotIndex = s.SlotIndex,
                    Visible = s.Visible,
                    WidgetKey = s.WidgetKey,
                    WidgetOptions = s.WidgetOptions == null
                        ? new List<TopAreaWidgetOption>()
                        : s.WidgetOptions.Select(option => new TopAreaWidgetOption
                        {
                            Key = option.Key,
                            Value = option.Value
                        }).ToList(),
                    Title = s.Title,
                    ContentTemplate = s.ContentTemplate
                })
                .ToList();
        }

        private void MigrateLocalConfigWithBackup()
        {
            var store = new TopAreaLocalConfigStore();
            if (store.TryMigrateToCurrentSchemaWithBackup(out string message))
            {
                MessageBox.Show(message, "迁移完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(message, "迁移提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
