using System;

namespace YooAsset
{
    /// <summary>
    /// 初始化资源包裹操作
    /// </summary>
    public sealed class InitializePackageOperation : AsyncOperationBase
    {
        private enum ESteps
        {
            None,
            SetPlayMode,
            CheckOptions,
            CreateCore,
            InitFileSystem,
            Done,
        }

        private readonly ResourcePackage _package;
        private readonly InitializePackageOptions _options;
        private FileSystemHost _fileSystemHost;
        private InitializeFileSystemOperation _initializeFileSystemOp;
        private EPlayMode _playMode;
        private ESteps _steps = ESteps.None;

        internal InitializePackageOperation(ResourcePackage package, InitializePackageOptions options)
        {
            _package = package;
            _options = options;
        }
        /// <inheritdoc />
        protected override void InternalStart()
        {
            _steps = ESteps.SetPlayMode;
        }
        /// <inheritdoc />
        protected override void InternalUpdate()
        {
            if (_steps is ESteps.None or ESteps.Done)
                return;

            if (_steps == ESteps.SetPlayMode)
            {
                if (_options is EditorSimulateModeOptions)
                    _playMode = EPlayMode.EditorSimulateMode;
                else if (_options is OfflinePlayModeOptions)
                    _playMode = EPlayMode.OfflinePlayMode;
                else if (_options is HostPlayModeOptions)
                    _playMode = EPlayMode.HostPlayMode;
                else if (_options is WebPlayModeOptions)
                    _playMode = EPlayMode.WebPlayMode;
                else if (_options is CustomPlayModeOptions)
                    _playMode = EPlayMode.CustomPlayMode;
                else
                    throw new NotImplementedException($"Options type is not implemented: {_options.GetType().Name}.");

                _steps = ESteps.CheckOptions;
            }

            if (_steps == ESteps.CheckOptions)
            {
                // 检测初始化参数
                if (_options.BundleLoadingMaxConcurrency <= 0)
                {
                    _steps = ESteps.Done;
                    SetError($"{nameof(_options.BundleLoadingMaxConcurrency)} value must be greater than zero.");
                    YooLogger.LogError(Error);
                    return;
                }

                _steps = ESteps.CreateCore;
            }

            if (_steps == ESteps.CreateCore)
            {
                var packageName = _package.PackageName;
                var resourceManager = new ResourceManager(packageName);
                var fileSystemHost = new FileSystemHost(packageName);
                resourceManager.Initialize(_options, fileSystemHost);

                _fileSystemHost = fileSystemHost;
                _package.InternalInitialize(resourceManager, fileSystemHost);
                _steps = ESteps.InitFileSystem;
            }

            if (_steps == ESteps.InitFileSystem)
            {
                if (_initializeFileSystemOp == null)
                {
                    if (_playMode == EPlayMode.EditorSimulateMode)
                    {
                        if(_options is not EditorSimulateModeOptions initializeParameters)
                            throw new InvalidOperationException($"{nameof(initializeParameters)} is null.");
                        _initializeFileSystemOp = _fileSystemHost.InitializeAsync(initializeParameters.EditorFileSystemParameters);
                    }
                    else if (_playMode == EPlayMode.OfflinePlayMode)
                    {
                        if(_options is not OfflinePlayModeOptions initializeParameters)
                            throw new InvalidOperationException($"{nameof(initializeParameters)} is null.");
                        _initializeFileSystemOp = _fileSystemHost.InitializeAsync(initializeParameters.BuiltinFileSystemParameters);
                    }
                    else if (_playMode == EPlayMode.HostPlayMode)
                    {
                        if(_options is not HostPlayModeOptions initializeParameters)
                            throw new InvalidOperationException($"{nameof(initializeParameters)} is null.");
                        _initializeFileSystemOp = _fileSystemHost.InitializeAsync(initializeParameters.BuiltinFileSystemParameters, initializeParameters.CacheFileSystemParameters);
                    }
                    else if (_playMode == EPlayMode.WebPlayMode)
                    {
                        if(_options is not WebPlayModeOptions initializeParameters)
                            throw new InvalidOperationException($"{nameof(initializeParameters)} is null.");
                        _initializeFileSystemOp = _fileSystemHost.InitializeAsync(initializeParameters.WebServerFileSystemParameters, initializeParameters.WebNetworkFileSystemParameters);
                    }
                    else if (_playMode == EPlayMode.CustomPlayMode)
                    {
                        if(_options is not CustomPlayModeOptions initializeParameters)
                            throw new InvalidOperationException($"{nameof(initializeParameters)} is null.");
                        _initializeFileSystemOp = _fileSystemHost.InitializeAsync(initializeParameters.FileSystemParameterList);
                    }
                    else
                    {
                        throw new NotImplementedException($"Play mode is not implemented: {_playMode}.");
                    }

                    _initializeFileSystemOp.StartOperation();
                    AddChildOperation(_initializeFileSystemOp);
                }

                _initializeFileSystemOp.UpdateOperation();
                if (!_initializeFileSystemOp.IsDone)
                    return;

                if (_initializeFileSystemOp.Status == EOperationStatus.Succeeded)
                {
                    _steps = ESteps.Done;
                    SetResult();
                }
                else
                {
                    _steps = ESteps.Done;
                    SetError(_initializeFileSystemOp.Error);
                    YooLogger.LogError(Error);
                }
            }
        }
        /// <inheritdoc />
        protected override string InternalGetDescription()
        {
            return $"PlayMode: {_playMode}";
        }
    }
}