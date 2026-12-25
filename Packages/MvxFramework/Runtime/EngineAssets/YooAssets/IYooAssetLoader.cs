namespace MvxFramework.Runtime.EngineAssets.YooAssets
{
#nullable enable
    public interface IYooAssetLoader : IMvxUnityResourceLoader
    {
        string[] GetAddressKeys(string tag, string? extension);
        string[] GetAddressKeys(string[] tags, string? extension);
    }
}