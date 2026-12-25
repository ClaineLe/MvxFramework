#nullable enable
using System;
using Microsoft.Extensions.Logging;
using UnityEngine;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MvxFramework.Runtime.Logging
{
    /// <summary>
    /// 把 Microsoft.Extensions.Logging 的日志桥接到 UnityEngine.Debug。
    /// 因为框架 (MvxLogHost) 内部用的是 ILogger，只要注册进 AddLogging 的
    /// ILoggerFactory，框架自身的日志(如 MvxUnityUIThreadDispatcher 的
    /// LogTrace/LogWarning)也会输出到 Unity Console。
    /// 注册时机必须在 BuildServiceProvider() 之前，即 Bootstrap 的
    /// ConfigureServices 回调里 new 一个实例 AddProvider。
    /// </summary>
    public sealed class MvxUnityLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new UnityDebugLogger(categoryName);

        public void Dispose() { }

        private sealed class UnityDebugLogger : ILogger
        {
            private readonly string _category;

            public UnityDebugLogger(string category)
            {
                _category = category;
            }

            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
                Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (!IsEnabled(logLevel)) return;

                var message = formatter(state, exception);
                if (exception != null)
                    message += "\n" + exception;

                switch (logLevel)
                {
                    case LogLevel.Trace:
                    case LogLevel.Debug:
                    case LogLevel.Information:
                        Debug.Log($"[{_category}] {message}");
                        break;
                    case LogLevel.Warning:
                        Debug.LogWarning($"[{_category}] {message}");
                        break;
                    case LogLevel.Error:
                    case LogLevel.Critical:
                        Debug.LogError($"[{_category}] {message}");
                        break;
                }
            }
        }
    }
}
