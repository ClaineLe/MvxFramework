#nullable enable
using System;
using System.Threading.Tasks;
using MvvmCross.ViewModels;
using MvxCross.EngineAssets;
using MvxCross.Views;
using MvxFramework.Runtime.EngineAssets;
using UnityEngine;

namespace MvxFramework.Runtime.Views
{
    public class MvxUnityEngineViewCreator : MvxEngineViewCreator
    {
        private readonly IMvxUnityResourceLoader _assetLoader;

        public MvxUnityEngineViewCreator(IMvxUnityResourceLoader assetLoader,
            IMvxViewModelLoader viewModelLoader) : base(viewModelLoader)
        {
            _assetLoader = assetLoader;
        }

        protected override async Task<IMvxVisualNode> LoadVisualNode(Type viewType)
        {
            if (viewType.GetViewAssetKey() is not { } assetKey)
                assetKey = viewType.Name;    
                
            var asset = await _assetLoader.LoadAsync<GameObject>(assetKey);
            if (asset is null)
                throw new InvalidOperationException($"资源 '{assetKey}' 不是 GameObject(View: {viewType.Name})");

            var instance = UnityEngine.Object.Instantiate(asset);
            if (instance == null)
                throw new InvalidOperationException($"实例化失败: {assetKey}");

            instance.name = viewType.Name;
            instance.SetActive(false);
            
            return MvxUnityVisualNode.EnsureGet(instance);
        }

        public override Task DestroyViewAsync(IMvxEngineView engineView)
        {
            engineView.DisposeVisualNode();      // 不再硬转型、不再由外部管引用
            return Task.CompletedTask;
        }
    }
}
