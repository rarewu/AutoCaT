using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AutoCaT.Process
{
    public interface IProcessSelectionConfigProvider
    {
        ProcessSelectionConfig Load();
        void Save(ProcessSelectionConfig config);
        Task<ProcessSelectionConfig> TryLoadFromServerAsync();
    }

    public class ProcessSelectionLocalStore
    {
        public string ConfigPath { get; }

        public ProcessSelectionLocalStore(string configPath = null)
        {
            ConfigPath = string.IsNullOrWhiteSpace(configPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProcessSelectionConfig.xml")
                : configPath;
        }

        public ProcessSelectionConfig Load()
        {
            if (!File.Exists(ConfigPath))
            {
                ProcessSelectionConfig defaultConfig = BuildDefault();
                Save(defaultConfig);
                return defaultConfig;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProcessSelectionConfig));
                using (StreamReader reader = new StreamReader(ConfigPath))
                {
                    ProcessSelectionConfig config = serializer.Deserialize(reader) as ProcessSelectionConfig ?? BuildDefault();
                    config.Normalize();
                    return config;
                }
            }
            catch
            {
                return BuildDefault();
            }
        }

        public void Save(ProcessSelectionConfig config)
        {
            ProcessSelectionConfig target = config ?? BuildDefault();
            target.Normalize();

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProcessSelectionConfig));
                using (StreamWriter writer = new StreamWriter(ConfigPath))
                {
                    serializer.Serialize(writer, target);
                }
            }
            catch
            {
                // local config persistence failures should not crash UI.
            }
        }

        private static ProcessSelectionConfig BuildDefault()
        {
            ProcessProfile profile = ProcessProfileCatalog.Get(ProcessKey.StaticTest);
            return new ProcessSelectionConfig
            {
                ExecutionMode = ProcessExecutionMode.Single,
                SelectedProcesses =
                {
                    new ProcessSelectionItem
                    {
                        Key = ProcessKey.StaticTest,
                        DurationSeconds = profile?.CapturePolicy?.DurationSeconds ?? 600
                    }
                },
                LastUpdated = DateTime.Now
            };
        }
    }

    public class LocalFirstProcessSelectionConfigProvider : IProcessSelectionConfigProvider
    {
        private readonly ProcessSelectionLocalStore _localStore;
        private readonly IProcessSelectionConfigProvider _serverProvider;
        private readonly ProcessDefinitionStore _definitionStore;

        public LocalFirstProcessSelectionConfigProvider(
            ProcessSelectionLocalStore localStore = null,
            IProcessSelectionConfigProvider serverProvider = null,
            ProcessDefinitionStore definitionStore = null)
        {
            _localStore = localStore ?? new ProcessSelectionLocalStore();
            _serverProvider = serverProvider;
            _definitionStore = definitionStore ?? new ProcessDefinitionStore();
            ProcessProfileCatalog.SetCustomProfiles(_definitionStore.LoadCustomDefinitions());
        }

        public ProcessSelectionConfig Load()
        {
            return _localStore.Load();
        }

        public void Save(ProcessSelectionConfig config)
        {
            config.LastUpdated = DateTime.Now;
            _localStore.Save(config);
        }

        public async Task<ProcessSelectionConfig> TryLoadFromServerAsync()
        {
            if (_serverProvider == null)
            {
                return null;
            }

            try
            {
                ProcessSelectionConfig serverConfig = await _serverProvider.TryLoadFromServerAsync();
                if (serverConfig != null)
                {
                    Save(serverConfig);
                }

                return serverConfig;
            }
            catch
            {
                return null;
            }
        }

        public IReadOnlyList<ProcessProfile> LoadCustomDefinitions()
        {
            IReadOnlyList<ProcessProfile> profiles = _definitionStore.LoadCustomDefinitions();
            ProcessProfileCatalog.SetCustomProfiles(profiles);
            return profiles;
        }

        public void SaveCustomDefinitions(IReadOnlyList<ProcessProfile> profiles)
        {
            _definitionStore.SaveCustomDefinitions(profiles);
            ProcessProfileCatalog.SetCustomProfiles(profiles);
        }
    }

    public class ServerBackedProcessSelectionConfigProvider : IProcessSelectionConfigProvider
    {
        public ProcessSelectionConfig Load()
        {
            return new ProcessSelectionConfig();
        }

        public void Save(ProcessSelectionConfig config)
        {
            // Reserved for future implementation.
        }

        public Task<ProcessSelectionConfig> TryLoadFromServerAsync()
        {
            // Reserved for future implementation.
            return Task.FromResult<ProcessSelectionConfig>(null);
        }
    }
}
