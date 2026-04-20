using System;
using System.Collections.Generic;
using System.IO;

namespace AutoCaT.DataFlow
{
    public class SaveController
    {
        public bool IsSaving { get; private set; }
        public string CurrentSaveFolder { get; private set; }
        public DateTime? SaveStartTime { get; private set; }
        private Dictionary<string, string> _filePaths = new Dictionary<string, string>();

        public event EventHandler SaveStarted;
        public event EventHandler SaveStopped;

        public void StartSave(string baseFolder = null, string fileName = null)
        {
            if (IsSaving) return;

            string folder = baseFolder ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(folder);

            _filePaths.Clear();
            CurrentSaveFolder = folder;

            IsSaving = true;
            SaveStartTime = DateTime.Now;
            SaveStarted?.Invoke(this, EventArgs.Empty);
        }

        public string GetTxtDataFilePath(byte deviceIndex, byte channelIndex)
        {
            if (!IsSaving || string.IsNullOrEmpty(CurrentSaveFolder)) 
                return null;

            string key = $"{deviceIndex}_{channelIndex}";
            if (_filePaths.ContainsKey(key))
            {
                return _filePaths[key];
            }

            string fileName = $"CANFD_Data_CAN{deviceIndex + 1}_CH{channelIndex + 1}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string fullPath = Path.Combine(CurrentSaveFolder, fileName);
            _filePaths[key] = fullPath;
            return fullPath;
        }

        public string GetTxtDataFilePath(string positionKey)
        {
            if (!IsSaving || string.IsNullOrEmpty(CurrentSaveFolder) || string.IsNullOrWhiteSpace(positionKey))
            {
                return null;
            }

            if (_filePaths.ContainsKey(positionKey))
            {
                return _filePaths[positionKey];
            }

            string fileName = $"{positionKey}.txt";
            string fullPath = Path.Combine(CurrentSaveFolder, fileName);
            _filePaths[positionKey] = fullPath;
            return fullPath;
        }

        public void StopSave()
        {
            if (!IsSaving) return;

            IsSaving = false;
            _filePaths.Clear();
            SaveStopped?.Invoke(this, EventArgs.Empty);
        }

        public string GetRawDataFilePath()
        {
            if (string.IsNullOrEmpty(CurrentSaveFolder)) return null;
            return Path.Combine(CurrentSaveFolder, "raw_data.bin");
        }
    }
}
