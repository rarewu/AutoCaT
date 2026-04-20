using System;
using System.IO;
using System.Xml.Serialization;

namespace AutoCaT.UI.TopArea
{
    public class TopAreaLocalConfigStore
    {
        private static string ConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TopAreaLayoutConfig.xml");
        public static string ConfigFilePath => ConfigPath;

        public TopAreaConfigRoot Load()
        {
            if (!File.Exists(ConfigPath))
            {
                return TopAreaConfigRoot.CreateDefault();
            }

            try
            {
                var serializer = new XmlSerializer(typeof(TopAreaConfigRoot));
                using (var reader = new StreamReader(ConfigPath))
                {
                    var config = serializer.Deserialize(reader) as TopAreaConfigRoot;
                    config = config ?? TopAreaConfigRoot.CreateDefault();
                    config.Normalize();
                    return config;
                }
            }
            catch
            {
                return TopAreaConfigRoot.CreateDefault();
            }
        }

        public void Save(TopAreaConfigRoot config)
        {
            try
            {
                config?.Normalize();
                var serializer = new XmlSerializer(typeof(TopAreaConfigRoot));
                using (var writer = new StreamWriter(ConfigPath))
                {
                    serializer.Serialize(writer, config);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存顶部区域配置失败: {ex.Message}");
            }
        }

        public bool TryMigrateToCurrentSchemaWithBackup(out string message)
        {
            message = string.Empty;
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    message = "未找到本地配置文件，无需迁移。";
                    return false;
                }

                string backupPath = $"{ConfigPath}.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                File.Copy(ConfigPath, backupPath, overwrite: false);

                TopAreaConfigRoot config = Load();
                config.Normalize();
                Save(config);

                message = $"迁移完成。备份文件：{backupPath}";
                return true;
            }
            catch (Exception ex)
            {
                message = $"迁移失败：{ex.Message}";
                return false;
            }
        }
    }
}
