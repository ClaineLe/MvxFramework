#nullable enable
using MvvmCross.UI;

namespace MvvmCross.Plugin.Visibility.Platforms.UnityEngine
{
    [Preserve(AllMembers = true)]
    public class MvxUnityVisibility : IMvxNativeVisibility
    {
        public object ToNative(MvxVisibility visibility)
        {
            return visibility;
        }
    }
}