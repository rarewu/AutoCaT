using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface IActionScript
    {
        string ScriptPath { get; }
        Task LoadAsync(string path);
        Task ExecuteAsync(
            ITurntableController turntable,
            IChamberController chamber,
            IPowerController power,
            IProgress<int> progress,
            CancellationToken cancellationToken);
        void Pause();
        void Resume();
        void Stop();
    }

    public class TblCommand
    {
        public int IndexP { get; set; }
        public int IndexS { get; set; }
        public int IndexF { get; set; }
        public int IndexL { get; set; }
        public int TiltP { get; set; }
        public int TiltS { get; set; }
        public int TiltF { get; set; }
        public int TiltL { get; set; }
        public int InsMode { get; set; }
        public int SamplingDelay { get; set; }
    }

    public class CommandActionScript : IActionScript
    {
        private List<TblCommand> _commands;
        private bool _isPaused;
        private bool _isStopped;
        private ManualResetEventSlim _pauseEvent;

        public string ScriptPath { get; private set; }

        public CommandActionScript()
        {
            _commands = new List<TblCommand>();
            _pauseEvent = new ManualResetEventSlim(true);
        }

        public Task LoadAsync(string path)
        {
            ScriptPath = path;
            _commands.Clear();

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Script file not found: " + path);
            }

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();
                if (string.IsNullOrEmpty(trimmedLine))
                {
                    continue;
                }

                int commentPos = trimmedLine.IndexOf(';');
                if (commentPos >= 0)
                {
                    trimmedLine = trimmedLine.Substring(0, commentPos);
                }
                commentPos = trimmedLine.IndexOf('/');
                if (commentPos >= 0)
                {
                    trimmedLine = trimmedLine.Substring(0, commentPos);
                }
                commentPos = trimmedLine.IndexOf('#');
                if (commentPos >= 0)
                {
                    trimmedLine = trimmedLine.Substring(0, commentPos);
                }

                trimmedLine = trimmedLine.Trim();
                if (trimmedLine.Length < 10)
                {
                    continue;
                }

                TblCommand cmd = ParseTblLine(trimmedLine);
                if (cmd != null)
                {
                    _commands.Add(cmd);
                }
            }

            return Task.CompletedTask;
        }

        private TblCommand ParseTblLine(string line)
        {
            string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 10)
            {
                return null;
            }

            try
            {
                TblCommand cmd = new TblCommand
                {
                    IndexP = int.Parse(parts[0]),
                    IndexS = int.Parse(parts[1]),
                    IndexF = int.Parse(parts[2]),
                    IndexL = int.Parse(parts[3]),
                    TiltP = int.Parse(parts[4]),
                    TiltS = int.Parse(parts[5]),
                    TiltF = int.Parse(parts[6]),
                    TiltL = int.Parse(parts[7]),
                    InsMode = int.Parse(parts[8]),
                    SamplingDelay = int.Parse(parts[9])
                };
                return cmd;
            }
            catch
            {
                return null;
            }
        }

        public async Task ExecuteAsync(
            ITurntableController turntable,
            IChamberController chamber,
            IPowerController power,
            IProgress<int> progress,
            CancellationToken cancellationToken)
        {
            _isPaused = false;
            _isStopped = false;
            _pauseEvent.Set();

            for (int i = 0; i < _commands.Count; i++)
            {
                if (_isStopped)
                {
                    break;
                }

                _pauseEvent.Wait(cancellationToken);

                if (_isStopped)
                {
                    break;
                }

                TblCommand command = _commands[i];
                await ExecuteTblCommandAsync(command, turntable, cancellationToken);

                int progressPercent = (int)((double)(i + 1) / _commands.Count * 100);
                progress?.Report(progressPercent);

                if (command.SamplingDelay > 0)
                {
                    await Task.Delay(command.SamplingDelay * 1000, cancellationToken);
                }
            }
        }

        private async Task ExecuteTblCommandAsync(
            TblCommand cmd,
            ITurntableController turntable,
            CancellationToken cancellationToken)
        {
            if (turntable == null)
            {
                return;
            }

            if (cmd.IndexP == 2)
            {
                await turntable.SetVelocityAsync(cmd.IndexF, 0);
            }
            else if (cmd.TiltP == 2)
            {
                await turntable.SetVelocityAsync(0, cmd.TiltF);
            }
            else
            {
                await turntable.SetPositionAsync(cmd.IndexS, cmd.TiltS);

                DateTime timeout = DateTime.Now.AddSeconds(30);
                while (!cancellationToken.IsCancellationRequested && DateTime.Now < timeout)
                {
                    var state = await turntable.GetStateAsync();
                    if (state.IsReachedPosition)
                    {
                        break;
                    }
                    await Task.Delay(100, cancellationToken);
                }
            }
        }

        public void Pause()
        {
            _isPaused = true;
            _pauseEvent.Reset();
        }

        public void Resume()
        {
            _isPaused = false;
            _pauseEvent.Set();
        }

        public void Stop()
        {
            _isStopped = true;
            _pauseEvent.Set();
        }
    }
}
