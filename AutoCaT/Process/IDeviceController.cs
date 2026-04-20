using System;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface IDeviceController
    {
        bool IsConnected { get; }
        Task ConnectAsync();
        Task DisconnectAsync();
    }

    public interface ITurntableController : IDeviceController
    {
        Task SetPositionAsync(double innerPos, double outerPos);
        Task SetVelocityAsync(double innerVel, double outerVel);
        Task<TurntableState> GetStateAsync();
    }

    public interface IChamberController : IDeviceController
    {
        Task SetTemperatureAsync(double temperature);
        Task SetHumidityAsync(double humidity);
        Task<ChamberState> GetStateAsync();
    }

    public interface IPowerController : IDeviceController
    {
        Task TurnOnAsync(string channel);
        Task TurnOffAsync(string channel);
        Task<PowerState> GetStateAsync();
    }

    public class TurntableState
    {
        public double InnerPosition { get; set; }
        public double OuterPosition { get; set; }
        public double InnerVelocity { get; set; }
        public double OuterVelocity { get; set; }
        public bool IsReachedPosition { get; set; }
    }

    public class ChamberState
    {
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public bool IsReachedTemperature { get; set; }
    }

    public class PowerState
    {
        public string Channel { get; set; }
        public bool IsOn { get; set; }
    }
}
