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
#nullable enable
    public class MvxBackendConfigBootstrapStep : IMvxBootstrapStep
    {
        public string Name => "boot.step.backend_config";

        private readonly int _timeoutMilliseconds;
        public MvxBackendConfigBootstrapStep(int timeoutMilliseconds = 3000)
        {
            _timeoutMilliseconds = timeoutMilliseconds;
        }

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            var playMode = blackboard.Get<EPlayMode>();
            if (playMode == EPlayMode.EditorSimulateMode)
                return;

            var clientConfig = blackboard.Get<MvxClientConfig>();
            var bootstrapView = blackboard.Get<IMvxBootstrapView>();
            var localization = blackboard.Get<IMvxTextProvider>();
            
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var url = clientConfig.BuildBackendUrl(timestamp.ToString());
            if (string.IsNullOrWhiteSpace(url))
            {
                Debug.LogWarning("[Mvx] 未配置后台地址，跳过后台配置拉取");
                return;                
            }
            MvxBackendConfig? config;
            try
            {
                config = await MvxBootstrapUtil.LoadJsonAsync<MvxBackendConfig>(url, _timeoutMilliseconds, progress =>
                {
                    bootstrapView.SetProgress(progress, localization.Translate("boot.progress.loading_backend_config"));
                }, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                // 地址已配置，拉不到就是故障：网络异常、CDN 404、超时都会走到这里
                throw new InvalidOperationException($"后台配置拉取失败（地址已配置）：{url} — {ex.Message}", ex);
            }

            if (config == null)
                throw new InvalidOperationException($"后台配置内容无法解析（返回 null）：{url}");

            blackboard.Set(config);

        }
    }
}