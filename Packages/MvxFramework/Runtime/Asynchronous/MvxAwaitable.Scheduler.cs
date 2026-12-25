#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// 帧驱动的等待调度器：只由主线程 PlayerLoop（Update）推进，不使用任何线程 / Timer / ThreadPool。
    /// </summary>
    internal static class MvxAwaitableScheduler
    {
        private const string DriverName = "[MvxAwaitableDriver]";

        private static readonly List<MvxAwaitableBase> Active = new List<MvxAwaitableBase>();
        private static readonly List<MvxAwaitableBase> Pending = new List<MvxAwaitableBase>();

        private static bool _ticking;
        private static MvxAwaitableDriver? _driver;

        internal static void Enqueue(MvxAwaitableBase awaitable)
        {
            if (awaitable.IsCompleted || awaitable.Queued)
                return;

            EnsureDriver();

            awaitable.Queued = true;
            if (_ticking)
                Pending.Add(awaitable);
            else
                Active.Add(awaitable);
        }

        private static void EnsureDriver()
        {
            if (_driver != null)
                return;

            if (!Application.isPlaying)
                throw new InvalidOperationException("MvxAwaitable 依赖 Unity PlayerLoop，只能在 Play Mode / 运行时使用。");

            var go = new GameObject(DriverName) { hideFlags = HideFlags.HideInHierarchy };
            UnityEngine.Object.DontDestroyOnLoad(go);
            _driver = go.AddComponent<MvxAwaitableDriver>();
        }

        internal static void Tick()
        {
            if (_ticking)
                return;

            _ticking = true;
            try
            {
                var count = Active.Count;
                for (var i = 0; i < count; i++)
                {
                    var awaitable = Active[i];
                    if (awaitable.IsCompleted)
                        continue;

                    try
                    {
                        awaitable.Tick();
                    }
                    catch (Exception ex)
                    {
                        if (!awaitable.TrySetException(ex))
                            Debug.LogException(ex);
                    }
                }
            }
            finally
            {
                _ticking = false;
                Compact();
            }
        }

        private static void Compact()
        {
            for (var i = Active.Count - 1; i >= 0; i--)
            {
                if (!Active[i].IsCompleted)
                    continue;

                Active[i].Queued = false;
                Active.RemoveAt(i);
            }

            if (Pending.Count == 0)
                return;

            for (var i = 0; i < Pending.Count; i++)
            {
                var awaitable = Pending[i];
                if (awaitable.IsCompleted)
                {
                    awaitable.Queued = false;
                    continue;
                }

                Active.Add(awaitable);
            }

            Pending.Clear();
        }

        internal static void OnDriverDestroyed(MvxAwaitableDriver driver)
        {
            if (!ReferenceEquals(_driver, driver))
                return;

            _driver = null;
            _ticking = false;
            Active.Clear();
            Pending.Clear();
        }
    }
}
