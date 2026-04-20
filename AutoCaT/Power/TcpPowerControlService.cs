using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoCaT.Process;
using AutoCaT.UI.TopArea;

namespace AutoCaT.Power
{
    /// <summary>
    /// 电源 TCP 服务连接参数，默认指向 powersupply-main 本地服务。
    /// </summary>
    public class PowerServiceOptions
    {
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 8081;
        public int ConnectTimeoutMs { get; set; } = 800;
        public int ReadTimeoutMs { get; set; } = 1200;
        public int WriteTimeoutMs { get; set; } = 1200;
    }

    public interface IPowerControlService
    {
        bool TurnOn(out string errorMessage);
        bool TurnOff(out string errorMessage);
        bool SetVoltage(double voltage, out string errorMessage);
        bool SetVoltage(int channel, double voltage, out string errorMessage);
        bool TryReadCurrent(out double current, out string errorMessage);
        bool TryReadVoltage(out double voltage, out string errorMessage);
    }

    /// <summary>
    /// 对接 powersupply-main 的 TCP 客户端实现。
    /// 支持上电、断电、设置电压、读取电流/电压。
    /// </summary>
    public sealed class TcpPowerControlService : IPowerControlService, IDisposable
    {
        private readonly PowerServiceOptions _options;
        private readonly object _syncRoot = new object();

        public TcpPowerControlService(PowerServiceOptions options = null)
        {
            _options = options ?? new PowerServiceOptions();
        }

        public bool TurnOn(out string errorMessage)
        {
            return TryExecute("poweron", out _, out errorMessage);
        }

        public bool TurnOff(out string errorMessage)
        {
            return TryExecute("poweroff", out _, out errorMessage);
        }

        public bool SetVoltage(double voltage, out string errorMessage)
        {
            string value = voltage.ToString("0.###", CultureInfo.InvariantCulture);
            return TryExecute($"set voltage {value}", out _, out errorMessage);
        }

        public bool SetVoltage(int channel, double voltage, out string errorMessage)
        {
            if (channel <= 0)
            {
                errorMessage = "通道号必须大于 0。";
                return false;
            }

            string value = voltage.ToString("0.###", CultureInfo.InvariantCulture);
            // 协议兼容：set channel {N} volt {V}
            return TryExecute($"set channel {channel} volt {value}", out _, out errorMessage);
        }

        public bool TryReadCurrent(out double current, out string errorMessage)
        {
            return TryReadFirstValue("read all current", "I", out current, out errorMessage);
        }

        public bool TryReadVoltage(out double voltage, out string errorMessage)
        {
            return TryReadFirstValue("read all voltage", "V", out voltage, out errorMessage);
        }

        public void Dispose()
        {
            // 当前实现按命令短连接，不持有可释放的长期资源。
        }

        private bool TryReadFirstValue(string command, string prefix, out double value, out string errorMessage)
        {
            value = 0d;
            if (!TryExecute(command, out string response, out errorMessage))
            {
                return false;
            }

            if (!TryParseResponseValues(response, prefix, out List<double> values) || values.Count == 0)
            {
                errorMessage = $"无法解析电源返回值: {response}";
                return false;
            }

            value = values[0];
            return true;
        }

        private bool TryExecute(string command, out string response, out string errorMessage)
        {
            response = string.Empty;
            errorMessage = null;

            try
            {
                response = Execute(command);
                if (string.Equals(response, "OK", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (response.StartsWith("V", StringComparison.OrdinalIgnoreCase) ||
                    response.StartsWith("I", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                errorMessage = $"电源服务返回异常: {response}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private string Execute(string command)
        {
            lock (_syncRoot)
            {
                using (var client = new TcpClient())
                {
                    if (!client.ConnectAsync(_options.Host, _options.Port).Wait(_options.ConnectTimeoutMs))
                    {
                        throw new TimeoutException($"连接电源服务超时: {_options.Host}:{_options.Port}");
                    }

                    using (NetworkStream stream = client.GetStream())
                    {
                        stream.ReadTimeout = _options.ReadTimeoutMs;
                        stream.WriteTimeout = _options.WriteTimeoutMs;

                        byte[] payload = Encoding.UTF8.GetBytes(command);
                        stream.Write(payload, 0, payload.Length);
                        stream.Flush();

                        byte[] buffer = new byte[1024];
                        int bytes = stream.Read(buffer, 0, buffer.Length);
                        if (bytes <= 0)
                        {
                            throw new InvalidOperationException("电源服务未返回响应。");
                        }

                        return Encoding.UTF8.GetString(buffer, 0, bytes).Trim();
                    }
                }
            }
        }

        private static bool TryParseResponseValues(string response, string prefix, out List<double> values)
        {
            values = new List<double>();
            if (string.IsNullOrWhiteSpace(response))
            {
                return false;
            }

            string[] parts = response.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                int index = part.IndexOf(':');
                if (index <= 0 || index >= part.Length - 1)
                {
                    continue;
                }

                string key = part.Substring(0, index).Trim();
                if (!key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string numberText = part.Substring(index + 1).Trim();
                if (double.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
                    || double.TryParse(numberText, NumberStyles.Float, CultureInfo.CurrentCulture, out parsed))
                {
                    values.Add(parsed);
                }
            }

            return values.Count > 0;
        }
    }

    /// <summary>
    /// TopArea 电源数据显示适配：从 TCP 服务读取电压/电流。
    /// </summary>
    public sealed class TcpPowerRealtimeSource : IPowerRealtimeSource
    {
        private readonly IPowerControlService _service;
        private readonly object _cacheLock = new object();
        private DateTime _lastRefreshUtc = DateTime.MinValue;
        private int _isRefreshing;
        private string _status = "离线";
        private string _voltage = "--";
        private string _current = "--";
        private readonly TimeSpan _refreshInterval = TimeSpan.FromSeconds(1);

        public TcpPowerRealtimeSource(IPowerControlService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public (string status, string voltage, string current) GetPower(Communications.ICommunicator communicator)
        {
            DateTime now = DateTime.UtcNow;
            if ((now - _lastRefreshUtc) > _refreshInterval &&
                Interlocked.CompareExchange(ref _isRefreshing, 1, 0) == 0)
            {
                Task.Run(() => RefreshCache(now));
            }

            lock (_cacheLock)
            {
                return (_status, _voltage, _current);
            }
        }

        private void RefreshCache(DateTime requestTimeUtc)
        {
            try
            {
                bool hasVoltage = _service.TryReadVoltage(out double voltage, out _);
                bool hasCurrent = _service.TryReadCurrent(out double current, out string currentError);

                string nextStatus;
                string nextVoltage;
                string nextCurrent;

                if (!hasVoltage && !hasCurrent)
                {
                    string message = string.IsNullOrWhiteSpace(currentError) ? "离线" : "离线";
                    nextStatus = message;
                    nextVoltage = "--";
                    nextCurrent = "--";
                }
                else
                {
                    nextStatus = "在线";
                    nextVoltage = hasVoltage ? voltage.ToString("0.00", CultureInfo.InvariantCulture) + "V" : "--";
                    nextCurrent = hasCurrent ? current.ToString("0.00", CultureInfo.InvariantCulture) + "A" : "--";
                }

                lock (_cacheLock)
                {
                    _status = nextStatus;
                    _voltage = nextVoltage;
                    _current = nextCurrent;
                    _lastRefreshUtc = requestTimeUtc;
                }
            }
            catch
            {
                lock (_cacheLock)
                {
                    _status = "离线";
                    _voltage = "--";
                    _current = "--";
                    _lastRefreshUtc = requestTimeUtc;
                }
            }
            finally
            {
                Interlocked.Exchange(ref _isRefreshing, 0);
            }
        }
    }

    /// <summary>
    /// 工序层设备控制适配器：复用同一 TCP 客户端实现 IPowerController。
    /// </summary>
    public sealed class TcpPowerController : IPowerController
    {
        private readonly IPowerControlService _service;

        public TcpPowerController(IPowerControlService service = null)
        {
            _service = service ?? new TcpPowerControlService();
        }

        public bool IsConnected
        {
            get
            {
                return _service.TryReadVoltage(out _, out _);
            }
        }

        public Task ConnectAsync()
        {
            // 读一次电压作为连通性探测。
            _service.TryReadVoltage(out _, out _);
            return Task.CompletedTask;
        }

        public Task DisconnectAsync()
        {
            return Task.CompletedTask;
        }

        public Task TurnOnAsync(string channel)
        {
            if (!_service.TurnOn(out string error))
            {
                throw new InvalidOperationException(error);
            }

            return Task.CompletedTask;
        }

        public Task TurnOffAsync(string channel)
        {
            if (!_service.TurnOff(out string error))
            {
                throw new InvalidOperationException(error);
            }

            return Task.CompletedTask;
        }

        public Task<PowerState> GetStateAsync()
        {
            bool on = _service.TryReadCurrent(out _, out _);
            return Task.FromResult(new PowerState
            {
                Channel = "ALL",
                IsOn = on
            });
        }
    }
}
