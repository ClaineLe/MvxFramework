using System.Collections.Generic;
using HybridCLR;
using HybridCLR.Commands;
using HybridCLR.Settings;
using UnityEditor;

namespace MvxGame.Editor.Builder
{
    internal sealed class MvxHybridClrAssemblyGenerator
    {
        public string DisplayName => "HybridCLR";

        public bool IsEnabled => HybridCLRSettings.instance.enable;

        public bool Supports(BuildTarget target) =>
            target is BuildTarget.Android
                or BuildTarget.iOS
                or BuildTarget.WebGL
                or BuildTarget.StandaloneWindows64
                or BuildTarget.StandaloneOSX
                or BuildTarget.StandaloneLinux64;

        public IReadOnlyList<string> GetAssemblyNames()
            => SettingsUtil.HotUpdateAssemblyNamesExcludePreserved;

        public void Compile(BuildTarget target, bool development, string outputDirectory)
            => CompileDllCommand.CompileDll(outputDirectory, target, development);
    }
}