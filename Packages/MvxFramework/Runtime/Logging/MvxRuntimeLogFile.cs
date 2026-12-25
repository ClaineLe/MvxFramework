#nullable enable
using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace MvxFramework.Runtime.Logging
{
    /// <summary>
    /// 把 Unity Console 的全部输出（Debug.Log/Warning/Error 及异常）实时写入本地文件。
    /// 每次运行自动创建一个毫秒级时间戳命名的新文件，例如：
    ///   <项目根>/Logs/RuntimeLogs/20261109_153012_345.log
    /// 通过 RuntimeInitializeOnLoadMethod 在场景加载前自动启动，无需任何手动初始化。
    /// </summary>
    public static class MvxRuntimeLogFile
    {
        private const string FolderName = "RuntimeLogs";

        private static readonly object Gate = new();
        private static StreamWriter? _writer;
        private static bool _started;

        /// <summary>当前运行对应的日志文件路径；未启动或启动失败时为 null。</summary>
        public static string? CurrentFilePath { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoStart()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // WebGL 没有本地文件写入能力，直接跳过
            return;
#else
            Start();
#endif
        }

        public static void Start()
        {
            if (_started) return;
            _started = true;

            try
            {
                var dir = GetLogDirectory();
                Directory.CreateDirectory(dir);

                // 毫秒级时间戳：yyyyMMdd_HHmmss_fff
                var stem = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                var path = Path.Combine(dir, stem + ".log");
                // 极端情况下同一毫秒内启动多次，避免覆盖
                for (var i = 1; File.Exists(path); i++)
                    path = Path.Combine(dir, $"{stem}_{i}.log");

                var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
                _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
                CurrentFilePath = path;

                Application.logMessageReceivedThreaded += OnLog;
                Application.quitting += Stop;

                OnLog($"[MvxLog] 日志开始：{path}", string.Empty, LogType.Log);
            }
            catch (Exception ex)
            {
                _started = false;
                Debug.LogWarning($"[MvxLog] 初始化日志文件失败，本次仅输出到 Console：{ex.Message}");
            }
        }

        public static void Stop()
        {
            if (!_started) return;
            _started = false;

            Application.logMessageReceivedThreaded -= OnLog;
            Application.quitting -= Stop;

            lock (Gate)
            {
                try
                {
                    _writer?.Flush();
                    _writer?.Dispose();
                }
                catch
                {
                    // 退出阶段忽略，避免打断退出流程
                }

                _writer = null;
            }
        }

        private static void OnLog(string condition, string stackTrace, LogType type)
        {
            var writer = _writer;
            if (writer == null) return;

            var level = type switch
            {
                LogType.Error or LogType.Exception or LogType.Assert => "ERROR",
                LogType.Warning => "WARN",
                _ => "INFO",
            };

            var line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] {condition}";
            if (!string.IsNullOrEmpty(stackTrace))
                line += Environment.NewLine + stackTrace;

            lock (Gate)
            {
                try
                {
                    writer.WriteLine(line);
                }
                catch
                {
                    // 文件被占用 / 磁盘满时不再抛异常打断游戏
                }
            }
        }

        private static string GetLogDirectory()
        {
#if UNITY_EDITOR
            // <项目根>/Logs/RuntimeLogs，与 Unity 自己的 Logs 目录分开
            var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath;
            return Path.Combine(projectRoot, "Logs", FolderName);
#else
            return Path.Combine(Application.persistentDataPath, FolderName);
#endif
        }
    }
}
