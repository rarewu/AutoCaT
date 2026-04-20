using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class JiujiangTurntableController : ITurntableController
    {
        private Turntable.Jiujiang _jiujiang;
        private string _portName;
        private int _baudRate;
        private bool _isConnected;

        public bool IsConnected => _isConnected;

        public JiujiangTurntableController(string portName, int baudRate = 115200)
        {
            _portName = portName;
            _baudRate = baudRate;
            _isConnected = false;
        }

        public Task ConnectAsync()
        {
            if (_isConnected)
            {
                return Task.CompletedTask;
            }

            try
            {
                _jiujiang = new Turntable.Jiujiang(_portName, _baudRate, Parity.None, 8, StopBits.One);
                _isConnected = true;
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to connect to turntable: " + ex.Message, ex);
            }
        }

        public Task DisconnectAsync()
        {
            _jiujiang = null;
            _isConnected = false;
            return Task.CompletedTask;
        }

        public Task SetPositionAsync(double innerPos, double outerPos)
        {
            if (!_isConnected || _jiujiang == null)
            {
                throw new InvalidOperationException("Turntable is not connected");
            }

            return Task.Run(() =>
            {
                int vel = 10;
                int acc = 100;

                if (innerPos != 0)
                {
                    _jiujiang.TurntableAngle((int)innerPos, vel, acc, 1);
                }

                if (outerPos != 0)
                {
                    _jiujiang.TurntableAngle((int)outerPos, vel, acc, 2);
                }
            });
        }

        public Task SetVelocityAsync(double innerVel, double outerVel)
        {
            if (!_isConnected || _jiujiang == null)
            {
                throw new InvalidOperationException("Turntable is not connected");
            }

            return Task.Run(() =>
            {
                int acc = 100;

                if (innerVel != 0)
                {
                    _jiujiang.TurntableVel((int)innerVel, acc, 1);
                }

                if (outerVel != 0)
                {
                    _jiujiang.TurntableVel((int)outerVel, acc, 2);
                }
            });
        }

        public Task<TurntableState> GetStateAsync()
        {
            if (!_isConnected || _jiujiang == null)
            {
                return Task.FromResult(new TurntableState());
            }

            var state = new TurntableState
            {
                InnerPosition = Turntable.Jiujiang.tableState.innerpos,
                OuterPosition = Turntable.Jiujiang.tableState.outerpos,
                InnerVelocity = Turntable.Jiujiang.tableState.innervel,
                OuterVelocity = Turntable.Jiujiang.tableState.outervel,
                IsReachedPosition = Turntable.Jiujiang.tableState.state4 == 1 || Turntable.Jiujiang.tableState.state8 == 1
            };

            return Task.FromResult(state);
        }
    }
}
