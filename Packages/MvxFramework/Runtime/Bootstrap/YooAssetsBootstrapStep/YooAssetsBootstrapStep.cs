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
    public sealed class YooAssetsBootstrapStep : IMvxBootstrapStep
    {
        public string Name => MvxL10n.StepYooAssets;

        private readonly string _packageName;
        private readonly int _timeoutSeconds;

        public YooAssetsBootstrapStep(string? packageName, int timeoutSeconds)
        {
            if (string.IsNullOrWhiteSpace(packageName))
                throw new ArgumentException("packageName 不能为空。", nameof(packageName));
            
            _packageName = packageName;
            _timeoutSeconds = timeoutSeconds;
        }

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            if (!YooAssets.IsInitialized)
                YooAssets.Initialize();

            var package = YooAssets.TryGetPackage(_packageName, out var existed)
                ? existed : YooAssets.CreatePackage(_packageName);

            var bootstrapView = blackboard.Get<IMvxBootstrapView>();
            var playModel = blackboard.Get<EPlayMode>();
            if (playModel == EPlayMode.None)
                throw new ArgumentException("必须指定运行模式。", nameof(playModel));
            
            if (!blackboard.TryGet<MvxClientConfig>(out var clientProfile) || clientProfile == null)
                throw new InvalidOperationException("热更流程中，没有找到本地 ClientProfile。");

            if (package.InitializeStatus == EOperationStatus.Succeeded)
            {
                blackboard.Set(package);
                return;
            }

            IRemoteService? remoteService = null;
            if (playModel is EPlayMode.HostPlayMode or EPlayMode.WebPlayMode)
            {
                var resourceHostServerUrl = clientProfile.BuildResourceUrl();

                // 只有"没有资源地址"才算单机包；版本号缺失交给 UpdateBootstrapStep 走远端版本指针
                if (string.IsNullOrWhiteSpace(resourceHostServerUrl))
                {
                    Debug.LogWarning("[Mvx] 未配置资源地址，降级离线模式");
                    playModel = EPlayMode.OfflinePlayMode;
                    blackboard.Set(playModel);
                }
                else
                {
                    if (blackboard.TryGet<MvxBackendConfig>(out var backendConfig) &&
                        backendConfig != null &&
                        !string.IsNullOrWhiteSpace(backendConfig.latestResVersion))
                    {
                        var version = backendConfig.latestResVersion.Trim();
                        resourceHostServerUrl =
                            $"{resourceHostServerUrl.TrimEnd('/')}/{Uri.EscapeDataString(version)}";
                    }

                    remoteService = new MvxRemoteService(
                        resourceHostServerUrl, resourceHostServerUrl, _packageName);
                }
            }
            
            var initOp = package.InitializePackageAsync(CreateInitializeOptions(playModel, remoteService));
            var textProvider = blackboard.Get<IMvxTextProvider>();
            var operationName = textProvider.Translate(MvxL10n.TextInitPackage);
            await MvxBootstrapUtil.AwaitOpAsync(operationName, initOp, bootstrapView, ct, _timeoutSeconds);
            if (initOp.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"YooAsset 初始化失败: {initOp.Error}");
            
            blackboard.Set(package);
        }

        // ───────────────── 运行模式 → 初始化选项 ─────────────────

        private InitializePackageOptions CreateInitializeOptions(EPlayMode playMode, IRemoteService? remoteService)
        {
            switch (playMode)
            {
                case EPlayMode.EditorSimulateMode: return CreateEditorSimulateModeOptions();
                case EPlayMode.OfflinePlayMode:    return CreateOfflinePlayModeOptions();
                case EPlayMode.HostPlayMode:       return CreateHostPlayModeOptions(remoteService);
                case EPlayMode.WebPlayMode:        return CreateWebPlayModeOptions(remoteService);
                case EPlayMode.CustomPlayMode:     return CreateCustomPlayModeOptions(remoteService);
                default:
                    throw new NotSupportedException($"不支持的运行模式: {playMode}");
            }
        }

#if UNITY_EDITOR
        private InitializePackageOptions CreateEditorSimulateModeOptions()
        {
            var buildResult = EditorSimulateBuildInvoker.Build(
                _packageName, (int)EBundleType.VirtualAssetBundle);
            return new EditorSimulateModeOptions
            {
                EditorFileSystemParameters =
                    FileSystemParameters.CreateDefaultEditorFileSystemParameters(
                        buildResult.PackageRootDirectory),
            };
        }
#else
        private InitializePackageOptions CreateEditorSimulateModeOptions()
            => throw new PlatformNotSupportedException("编辑器模拟模式仅支持在 Unity 编辑器下运行。");
#endif

        // 离线：只读内置资源（StreamingAssets）
        private InitializePackageOptions CreateOfflinePlayModeOptions()
            => new OfflinePlayModeOptions
            {
                BuiltinFileSystemParameters =
                    FileSystemParameters.CreateDefaultBuiltinFileSystemParameters(),
            };

        // 联机：内置 + 沙盒（走远端下载）
        private InitializePackageOptions CreateHostPlayModeOptions(IRemoteService? remoteService)
        {
            if (remoteService == null)
                throw new ArgumentNullException(nameof(remoteService));
            
            var builtin = FileSystemParameters.CreateDefaultBuiltinFileSystemParameters();
            builtin.AddParameter(EFileSystemParameter.CopyBuiltinPackageManifest, true);

            var sandbox = FileSystemParameters.CreateDefaultSandboxFileSystemParameters(remoteService);
            sandbox.AddParameter(EFileSystemParameter.DownloadMaxConcurrency, 5);
            sandbox.AddParameter(EFileSystemParameter.DownloadMaxRequestPerFrame, 1);
            sandbox.AddParameter(EFileSystemParameter.DownloadWatchdogTimeout, 10);

            return new HostPlayModeOptions
            {
                BuiltinFileSystemParameters = builtin,
                CacheFileSystemParameters = sandbox,
            };
        }

        // Web：小游戏走 WebNetwork，普通 WebGL 走 WebServer
        private InitializePackageOptions CreateWebPlayModeOptions(IRemoteService? remoteService)
        {
            if (remoteService == null)
                throw new ArgumentNullException(nameof(remoteService));
#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME) && !UNITY_EDITOR

            // 微信小游戏等：需自建缓存目录 + 远端服务
            return new WebPlayModeOptions
            {
                WebNetworkFileSystemParameters =
                    FileSystemParameters.CreateDefaultWebNetworkFileSystemParameters(remoteService),
            };
#else
            // 普通 WebGL / 编辑器：同源 WebServer
            return new WebPlayModeOptions
            {
                WebServerFileSystemParameters =
                    FileSystemParameters.CreateDefaultWebServerFileSystemParameters(),
                
                WebNetworkFileSystemParameters =
                    FileSystemParameters.CreateDefaultWebNetworkFileSystemParameters(remoteService),
            };
#endif
        }

        // 自定义：由业务自行组合文件系统列表（最后一个为主文件系统）
        private InitializePackageOptions CreateCustomPlayModeOptions(IRemoteService? remoteService)
        {
            if (remoteService == null)
                throw new ArgumentNullException(nameof(remoteService));
            
            var options = new CustomPlayModeOptions();
            options.FileSystemParameterList.Add(
                FileSystemParameters.CreateDefaultBuiltinFileSystemParameters());
            options.FileSystemParameterList.Add(
                FileSystemParameters.CreateDefaultSandboxFileSystemParameters(remoteService));
            return options;
        }
    }
}
