using System;
using System.IO;
using System.Xml.Serialization;

namespace AutoCaT
{
    public class FixtureConfig
    {
        public static event Action Saved;

        public int FixtureCount { get; set; } = 3;
        public int McusPerFixture { get; set; } = 15;
        public int ImusPerMcu { get; set; } = 24;
        public int ImusPerRow { get; set; } = 24;
        public int McusPerRow { get; set; } = 1;

        private static string ConfigFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FixtureConfig.xml");

        public static FixtureConfig Load()
        {
            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(FixtureConfig));
                    using (StreamReader reader = new StreamReader(ConfigFilePath))
                    {
                        return (FixtureConfig)serializer.Deserialize(reader);
                    }
                }
                catch
                {
                    return new FixtureConfig();
                }
            }
            return new FixtureConfig();
        }

        public void Save()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(FixtureConfig));
                using (StreamWriter writer = new StreamWriter(ConfigFilePath))
                {
                    serializer.Serialize(writer, this);
                }

                Saved?.Invoke();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存配置失败: {ex.Message}");
            }
        }
    }
}
