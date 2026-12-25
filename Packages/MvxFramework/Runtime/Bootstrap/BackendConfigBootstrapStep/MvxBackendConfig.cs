using System;
using System.Collections.Generic;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    [Serializable]
    public class MvxBackendConfig
    {
        public string latestAppVersion = "";
        public string appUpdateUrl = "";
        
        public string latestResVersion = "";
        public string previewResVersion = "";
        
        public Dictionary<string, string>? FeatureFlags;
    }
}