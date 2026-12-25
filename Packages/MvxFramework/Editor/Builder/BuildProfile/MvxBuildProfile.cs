using System;
using UnityEditor;

namespace MvxGame.Editor.Builder
{
    [Serializable]
    public sealed class MvxBuildProfile
    {
        public string name;
        public string appName;
        public string buildTarget;         // Android / iOS / WebGL / StandaloneWindows64
        public string applicationIdentifier;
        public bool buildAppBundle;
        public string outputExtension;
        public string backendHostService;
        public string backendPathTemplate;
        public string[] addressableTags = Array.Empty<string>();
        public string[] defineSymbols = Array.Empty<string>();

        public string loginMode;
        public string loginHostService;
        public string loginPathTemplate;
        public string gameHostService;
        public string gamePathTemplate;
        
        public string resourceHostServer;
        public string resourcePathTemplate;
        public string initialLanguage;
        public string fallbackLanguage;
        public string[] availableLanguages = Array.Empty<string>();

        public BuildTarget Target =>
            (BuildTarget)Enum.Parse(typeof(BuildTarget), buildTarget, ignoreCase: true);
    }

    [Serializable]
    public sealed class MvxBuildProfilesFile
    {
        public MvxBuildProfile[] profiles = Array.Empty<MvxBuildProfile>();
    }
}