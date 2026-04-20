using System;
using System.IO;
using System.Xml.Serialization;

namespace AutoCaT
{
    /// <summary>
    /// 串口侧 IMU 网格：串口 → MCU → IMU 三层，独立于 CAN 的 <see cref="FixtureConfig"/>。
    /// </summary>
    public class SerialImuGridConfig
    {
        public int McusPerPort { get; set; } = 8;
        public int ImusPerMcu { get; set; } = 9;
        public int ImusPerRow { get; set; } = 18;
        public int McusPerRow { get; set; } = 2;

        private static string ConfigFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SerialImuGridConfig.xml");

        public static event Action Saved;

        public static SerialImuGridConfig Load()
        {
            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(SerialImuGridConfig));
                    using (StreamReader reader = new StreamReader(ConfigFilePath))
                    {
                        return (SerialImuGridConfig)serializer.Deserialize(reader);
                    }
                }
                catch
                {
                    return new SerialImuGridConfig();
                }
            }

            return new SerialImuGridConfig();
        }

        public void Save()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SerialImuGridConfig));
                using (StreamWriter writer = new StreamWriter(ConfigFilePath))
                {
                    serializer.Serialize(writer, this);
                }

                Saved?.Invoke();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存串口 IMU 配置失败: {ex.Message}");
            }
        }
    }
}
