using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface IRemoteTurntableActionSource
    {
        Task<string> FetchJsonAsync(ProcessKey processKey);
    }

    public class ServerFirstTurntableActionProvider : ITurntableActionConfigProvider
    {
        private readonly IRemoteTurntableActionSource _remoteSource;
        private readonly string _cacheDirectory;

        public ServerFirstTurntableActionProvider(IRemoteTurntableActionSource remoteSource = null, string cacheDirectory = null)
        {
            _remoteSource = remoteSource;
            _cacheDirectory = string.IsNullOrWhiteSpace(cacheDirectory)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TurntableActionCache")
                : cacheDirectory;
        }

        public async Task<TurntableActionConfig> LoadAsync(ProcessKey processKey)
        {
            TurntableActionConfig fromServer = await TryLoadFromServerAsync(processKey);
            if (fromServer != null)
            {
                SaveCache(processKey, fromServer);
                return fromServer;
            }

            TurntableActionConfig fromCache = TryLoadFromCache(processKey);
            if (fromCache != null)
            {
                return fromCache;
            }

            return BuildFallback(processKey);
        }

        private async Task<TurntableActionConfig> TryLoadFromServerAsync(ProcessKey processKey)
        {
            if (_remoteSource == null)
            {
                return null;
            }

            try
            {
                string json = await _remoteSource.FetchJsonAsync(processKey);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                TurntableActionConfig config = Deserialize(json);
                return TurntableActionConfigValidator.Validate(config, out _) ? config : null;
            }
            catch
            {
                return null;
            }
        }

        private TurntableActionConfig TryLoadFromCache(ProcessKey processKey)
        {
            try
            {
                string path = GetCacheFilePath(processKey);
                if (!File.Exists(path))
                {
                    return null;
                }

                string json = File.ReadAllText(path, Encoding.UTF8);
                TurntableActionConfig config = Deserialize(json);
                return TurntableActionConfigValidator.Validate(config, out _) ? config : null;
            }
            catch
            {
                return null;
            }
        }

        private void SaveCache(ProcessKey processKey, TurntableActionConfig config)
        {
            try
            {
                Directory.CreateDirectory(_cacheDirectory);
                string path = GetCacheFilePath(processKey);
                File.WriteAllText(path, Serialize(config), Encoding.UTF8);
            }
            catch
            {
                // ignore cache write failure
            }
        }

        private string GetCacheFilePath(ProcessKey processKey)
        {
            return Path.Combine(_cacheDirectory, processKey + ".json");
        }

        private static string Serialize(TurntableActionConfig config)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(TurntableActionConfig));
            using (var ms = new MemoryStream())
            {
                serializer.WriteObject(ms, config);
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static TurntableActionConfig Deserialize(string json)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(TurntableActionConfig));
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return serializer.ReadObject(ms) as TurntableActionConfig;
            }
        }

        private static TurntableActionConfig BuildFallback(ProcessKey processKey)
        {
            return new TurntableActionConfig
            {
                SchemaVersion = 1,
                ProcessKey = processKey.ToString(),
                TurntableModel = "Jiujiang",
                TemperatureSteps =
                {
                    new TurntableCalibrationTemperatureStep
                    {
                        StepId = "DefaultStep",
                        TargetTemperature = 25,
                        RampRate = 1,
                        SoakDurationSeconds = 0,
                        Actions =
                        {
                            new TurntableActionItem
                            {
                                ActionId = "A1",
                                InnerMode = TurntableRunMode.Position,
                                OuterMode = TurntableRunMode.Position,
                                TargetInnerPosition = 0,
                                TargetOuterPosition = 0,
                                CaptureEnabled = true,
                                CaptureTrigger = CaptureTriggerMode.AfterReached,
                                CaptureDurationSeconds = 5
                            }
                        }
                    }
                }
            };
        }
    }
}
