#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Localization;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 强更判定。必须在资源热更之前执行：版本不达标时不应下载任何资源。
    /// </summary>
    public sealed class AppVersionBootstrapStep : IMvxBootstrapStep
    {
        public string Name => "boot.step.app_version";
        private IMvxTextProvider _localization; 

        public Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            if (blackboard.Get<EPlayMode>() == EPlayMode.EditorSimulateMode)
                return Task.CompletedTask;               // 编辑器不拦，否则本地开发寸步难行

            if (!blackboard.TryGet<MvxBackendConfig>(out var backend) || backend is null)
                return Task.CompletedTask;               // 没配后台地址 → 不校验

            _localization = blackboard.Get<IMvxTextProvider>();
            
            var client = blackboard.Get<MvxClientConfig>();
            var view   = blackboard.Get<IMvxBootstrapView>();

            string current = client.appVersion ?? "";
            string min     = backend.latestAppVersion?.Trim() ?? "";

            if (min.Length == 0 || VersionComparer.Compare(current, min) >= 0)
            {
                Debug.Log($"[Mvx] 版本校验通过 app={current} require={min}");
                return Task.CompletedTask;
            }

            var url = backend.appUpdateUrl.Trim();

// 非 WebGL：没有更新地址就只剩「退出」，不能给一个点了没反应的按钮
#if UNITY_WEBGL
            bool canUpdate = true;   // WebGL 的「更新」= 重新加载页面，始终可用
#else
            bool canUpdate = url.Length > 0;
#endif

            Debug.LogWarning($"[Mvx] 版本过低 app={current} require={min} updateUrl={(canUpdate ? url : "空")}，进入强更流程");

            var title = _localization.Translate("boot.update.title");
            var message1 = _localization.Translate("boot.version.msg_update", current, min);
            var message2 = _localization.Translate("boot.version.msg_store", current);
            var exitText = _localization.Translate("boot.common.confirm");
            
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.None);
            view.ShowConfirm(
                title,
                canUpdate ? message1 : message2,
                canUpdate ? PlatformUpdateText : exitText,
                canUpdate ? exitText : null,
                ok =>
                {
                    if (canUpdate && ok) OpenUpdateUrl(url);
                    tcs.TrySetResult(ok);
                });

            return tcs.Task.ContinueWith(_ =>
            {
                Quit();
                throw new OperationCanceledException("版本过低，已进入更新流程");
            }, TaskScheduler.FromCurrentSynchronizationContext());

        }

        private string PlatformUpdateText
        {
#if UNITY_WEBGL
            get => _localization.Translate("boot.version.btn_refresh");
#else
            get => _localization.Translate("boot.version.btn_update");
#endif
        }

        private static void OpenUpdateUrl(string? url)
        {
#if UNITY_WEBGL
            // WebGL 的"更新"就是重新加载页面，拿到新部署的 wasm
            Application.OpenURL(string.IsNullOrEmpty(url) ? Application.absoluteURL : url);
#else
            if (!string.IsNullOrEmpty(url)) Application.OpenURL(url);
#endif
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    /// <summary>点分数字比较；字符串比较会把 "3.7.10" 判成小于 "3.7.9"。</summary>
    public static class VersionComparer
    {
        public static int Compare(string? a, string? b)
        {
            string[] pa = (a ?? "").Split('.');
            string[] pb = (b ?? "").Split('.');
            int n = Math.Max(pa.Length, pb.Length);

            for (int i = 0; i < n; i++)
            {
                int x = i < pa.Length && int.TryParse(pa[i], out var vx) ? vx : 0;
                int y = i < pb.Length && int.TryParse(pb[i], out var vy) ? vy : 0;
                if (x != y) return x.CompareTo(y);
            }
            return 0;
        }
    }
}
