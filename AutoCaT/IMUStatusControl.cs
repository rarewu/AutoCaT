using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutoCaT
{
    public partial class IMUStatusControl : UserControl
    {
        private Label lblSN;
        private Label lblStatus;
        private Label lblAcupoint;
        private Panel statusPanel;
        private Label lblSensor1;
        private Panel sensor1Panel;
        private Label lblSensor2;
        private Panel sensor2Panel;

        public IMUStatusControl()
        {
            InitializeComponent();
            this.Size = new Size(105, 45);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Margin = new Padding(1);
        }

        private void InitializeComponent()
        {
            // SN标签
            lblSN = new Label
            {
                Location = new Point(1, 1),
                Size = new Size(103, 12),
                Font = new Font("Microsoft YaHei UI", 7F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };

            // 状态面板（用于显示通信状态的颜色）
            statusPanel = new Panel
            {
                Location = new Point(1, 15),
                Size = new Size(33, 27),
                BackColor = Color.LightGreen
            };

            // 状态标签
            lblStatus = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(33, 27),
                Font = new Font("Microsoft YaHei UI", 6F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            statusPanel.Controls.Add(lblStatus);

            // Sensor1面板
            sensor1Panel = new Panel
            {
                Location = new Point(36, 15),
                Size = new Size(33, 27),
                BackColor = Color.LightGreen
            };

            // Sensor1标签
            lblSensor1 = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(33, 27),
                Font = new Font("Microsoft YaHei UI", 6F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            sensor1Panel.Controls.Add(lblSensor1);

            // Sensor2面板
            sensor2Panel = new Panel
            {
                Location = new Point(71, 15),
                Size = new Size(33, 27),
                BackColor = Color.LightGreen
            };

            // Sensor2标签
            lblSensor2 = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(33, 27),
                Font = new Font("Microsoft YaHei UI", 6F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            sensor2Panel.Controls.Add(lblSensor2);

            // 穴位标签
            lblAcupoint = new Label
            {
                Location = new Point(1, 12),
                Size = new Size(103, 9),
                Font = new Font("Microsoft YaHei UI", 6F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                ForeColor = Color.Gray
            };

            this.Controls.Add(lblSN);
            this.Controls.Add(lblAcupoint);
            this.Controls.Add(statusPanel);
            this.Controls.Add(sensor1Panel);
            this.Controls.Add(sensor2Panel);
        }

        public string SN
        {
            get { return lblSN.Text; }
            set { lblSN.Text = value; }
        }

        public string Status
        {
            get { return lblStatus.Text; }
            set
            {
                lblStatus.Text = value;
                // 根据状态设置背景色
                switch (value)
                {
                    case "正常":
                        statusPanel.BackColor = Color.LightGreen;
                        break;
                    case "异常":
                        statusPanel.BackColor = Color.LightCoral;
                        break;
                    case "离线":
                        statusPanel.BackColor = Color.LightGray;
                        break;
                    default:
                        statusPanel.BackColor = Color.LightYellow;
                        break;
                }
            }
        }

        public string Acupoint
        {
            get { return lblAcupoint.Text; }
            set { lblAcupoint.Text = value; }
        }

        public string Sensor1
        {
            get { return lblSensor1.Text; }
            set
            {
                lblSensor1.Text = value;
                // 根据状态设置背景色
                switch (value)
                {
                    case "正常":
                        sensor1Panel.BackColor = Color.LightGreen;
                        break;
                    case "异常":
                        sensor1Panel.BackColor = Color.LightCoral;
                        break;
                    case "离线":
                        sensor1Panel.BackColor = Color.LightGray;
                        break;
                    default:
                        sensor1Panel.BackColor = Color.LightYellow;
                        break;
                }
            }
        }

        public string Sensor2
        {
            get { return lblSensor2.Text; }
            set
            {
                lblSensor2.Text = value;
                // 根据状态设置背景色
                switch (value)
                {
                    case "正常":
                        sensor2Panel.BackColor = Color.LightGreen;
                        break;
                    case "异常":
                        sensor2Panel.BackColor = Color.LightCoral;
                        break;
                    case "离线":
                        sensor2Panel.BackColor = Color.LightGray;
                        break;
                    default:
                        sensor2Panel.BackColor = Color.LightYellow;
                        break;
                }
            }
        }

        public string FrameFormat { get; set; }
        public int DeviceIndex { get; set; }
        public int ChannelIndex { get; set; }
        public int IMUIndex { get; set; }
    }
}
