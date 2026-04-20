using System;
using System.Collections.Generic;

namespace AutoCaT.DataFlow
{
    public enum CaptureCommandType
    {
        StartCapture,
        StopCapture,
        SetSavePath,
        SetDuration,
        PauseCapture,
        ResumeCapture
    }

    public class CaptureCommand
    {
        public CaptureCommandType CommandType { get; set; }
        public Dictionary<string, object> Parameters { get; set; }

        public CaptureCommand(CaptureCommandType type)
        {
            CommandType = type;
            Parameters = new Dictionary<string, object>();
        }

        public T GetParameter<T>(string key, T defaultValue = default)
        {
            if (Parameters.TryGetValue(key, out var value) && value is T typedValue)
            {
                return typedValue;
            }
            return defaultValue;
        }

        public static CaptureCommand CreateStartCommand(string savePath, int? durationSeconds = null)
        {
            var command = new CaptureCommand(CaptureCommandType.StartCapture);
            command.Parameters["SavePath"] = savePath;
            if (durationSeconds.HasValue)
            {
                command.Parameters["Duration"] = durationSeconds.Value;
            }
            return command;
        }

        public static CaptureCommand CreateStopCommand()
        {
            return new CaptureCommand(CaptureCommandType.StopCapture);
        }
    }
}
