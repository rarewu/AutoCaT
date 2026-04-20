using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace AutoCaT
{
    public class ImuGridControl : Control
    {
        private List<ImuStatus> _imus = new List<ImuStatus>();
        private Dictionary<string, List<ImuStatus>> _grouped = new Dictionary<string, List<ImuStatus>>();

        public int Columns { get; set; } = 18;
        public int ItemHeight { get; set; } = 20;
        public int McusPerRow { get; set; } = 2;
        public int McuLabelWidth { get; set; } = 60;

        private int _itemWidth;
        private int _mcuWidth;
        private int _hoverIndex = -1;
        private ImuStatus _selectedImu;

        private Dictionary<Rectangle, ImuStatus> _hitMap = new Dictionary<Rectangle, ImuStatus>();

        private Font _cellFont;
        private readonly SolidBrush _brushCalibrated;
        private readonly SolidBrush _brushRaw;
        private readonly SolidBrush _brushWarning;
        private readonly SolidBrush _brushError;
        private readonly Pen _selectionPen;

        public ImuGridControl()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            _brushCalibrated = new SolidBrush(Color.FromArgb(204, 255, 204));
            _brushRaw = new SolidBrush(Color.FromArgb(204, 229, 255));
            _brushWarning = new SolidBrush(Color.FromArgb(255, 255, 204));
            _brushError = new SolidBrush(Color.FromArgb(255, 204, 204));
            _selectionPen = new Pen(Color.Blue, 3);

            EnsureCellFont();
            LoadConfig();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cellFont?.Dispose();
                _cellFont = null;
                _brushCalibrated.Dispose();
                _brushRaw.Dispose();
                _brushWarning.Dispose();
                _brushError.Dispose();
                _selectionPen.Dispose();
            }

            base.Dispose(disposing);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            EnsureCellFont();
        }

        private void EnsureCellFont()
        {
            _cellFont?.Dispose();
            _cellFont = new Font(Font.FontFamily, 7f, Font.Style, GraphicsUnit.Point);
        }

        public void LoadConfig()
        {
            var config = FixtureConfig.Load();
            Columns = config.ImusPerRow;
            McusPerRow = config.McusPerRow;
        }

        public void ApplyConfig(FixtureConfig config)
        {
            Columns = config.ImusPerRow;
            McusPerRow = config.McusPerRow;
            CalculateHeight();
            Invalidate();
        }

        public void ApplySerialImuGridConfig(SerialImuGridConfig config)
        {
            if (config == null)
            {
                return;
            }

            Columns = config.ImusPerRow;
            McusPerRow = config.McusPerRow;
            CalculateHeight();
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        public void SetData(List<ImuStatus> data)
        {
            _imus = data ?? new List<ImuStatus>();

            _grouped = _imus
                .GroupBy(x => x.Group ?? "Default")
                .ToDictionary(g => g.Key, g => g.ToList());

            CalculateHeight();
            Invalidate();
        }

        private void CalculateHeight()
        {
            if (_imus.Count == 0) return;

            int yOffset = 0;

            foreach (var group in _grouped)
            {
                yOffset += 25;

                var mcuGroups = group.Value.GroupBy(x => x.McuNumber).OrderBy(mcuGroup => mcuGroup.Key).ToList();
                int mcuRows = (mcuGroups.Count + McusPerRow - 1) / McusPerRow;
                yOffset += mcuRows * (ItemHeight + 5);

                yOffset += 10;
            }

            this.Height = yOffset + 10;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_imus.Count == 0) return;

            Graphics g = e.Graphics;

            _mcuWidth = this.ClientSize.Width / McusPerRow;
            _itemWidth = (_mcuWidth - McuLabelWidth) / Columns;

            _hitMap.Clear();

            int yOffset = 0;

            foreach (var group in _grouped)
            {
                g.DrawString(group.Key, Font, Brushes.Black, 5, yOffset);
                yOffset += 25;

                var mcuGroups = group.Value.GroupBy(x => x.McuNumber).OrderBy(mcuGroup => mcuGroup.Key).ToList();

                for (int mcuRowIndex = 0; mcuRowIndex < mcuGroups.Count; mcuRowIndex += McusPerRow)
                {
                    for (int mcuColIndex = 0; mcuColIndex < McusPerRow; mcuColIndex++)
                    {
                        int mcuIndex = mcuRowIndex + mcuColIndex;
                        if (mcuIndex >= mcuGroups.Count) break;

                        var mcuGroup = mcuGroups[mcuIndex];
                        int mcuX = mcuColIndex * _mcuWidth;

                        Rectangle mcuLabelRect = new Rectangle(
                            mcuX,
                            yOffset,
                            McuLabelWidth,
                            ItemHeight);

                        string mcuTitle = $"MCU {mcuGroup.Key}";
                        TextRenderer.DrawText(
                            g,
                            mcuTitle,
                            Font,
                            mcuLabelRect,
                            Color.DarkBlue,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                        var imusInMcu = mcuGroup.OrderBy(x => x.ImuInMcuIndex).ToList();

                        for (int i = 0; i < imusInMcu.Count; i++)
                        {
                            Rectangle rect = new Rectangle(
                                mcuX + McuLabelWidth + i * _itemWidth,
                                yOffset,
                                _itemWidth - 2,
                                ItemHeight - 2);

                            DrawItem(g, rect, imusInMcu[i]);

                            _hitMap[rect] = imusInMcu[i];
                        }
                    }

                    yOffset += ItemHeight + 5;
                }

                yOffset += 10;
            }
        }

        private void DrawItem(Graphics g, Rectangle rect, ImuStatus imu)
        {
            g.FillRectangle(GetBrushForState(imu), rect);

            if (imu == _selectedImu)
            {
                g.DrawRectangle(_selectionPen, rect);
            }

            g.DrawRectangle(Pens.Black, rect);

            string displayText = imu.IsSerial
                ? $"S{imu.SerialPortIndex + 1}-{imu.McuNumber + 1}-{imu.ImuInMcuIndex + 1}"
                : $"CAN{imu.CanPortNumber}-{imu.ChannelNumber}-{imu.McuNumber + 1}-{imu.ImuInMcuIndex + 1}";

            TextRenderer.DrawText(
                g,
                displayText,
                _cellFont,
                rect,
                Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private Brush GetBrushForState(ImuStatus imu)
        {
            switch (imu.DisplayState)
            {
                case ImuDisplayState.CalibratedWithSN:
                    return _brushCalibrated;
                case ImuDisplayState.RawWithSN:
                    return _brushRaw;
                case ImuDisplayState.HasSNButUpdateError:
                case ImuDisplayState.NoSNButHasUpdate:
                    return _brushWarning;
                case ImuDisplayState.NoSNNoUpdate:
                default:
                    return _brushError;
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            foreach (var kv in _hitMap)
            {
                if (kv.Key.Contains(e.Location))
                {
                    _selectedImu = kv.Value;
                    Invalidate();

                    UiEventBus.ImuSelected?.Invoke(kv.Value);
                    break;
                }
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            foreach (var kv in _hitMap)
            {
                if (kv.Key.Contains(e.Location))
                {
                    _selectedImu = kv.Value;
                    Invalidate();

                    UiEventBus.ImuDoubleClicked?.Invoke(kv.Value);
                    break;
                }
            }
        }
    }
}
