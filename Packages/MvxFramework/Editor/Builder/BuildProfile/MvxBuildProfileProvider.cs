using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Builder
{
    public static class MvxBuildProfileProvider
    {
        public const string FilePath = "ProjectSettings/MvxBuildProfiles.json";

        public static MvxBuildProfile Load(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("缺少 -profile。");

            var all = LoadAll();
            var profile = all.FirstOrDefault(p =>
                string.Equals(p.name, name.Trim(), StringComparison.OrdinalIgnoreCase));

            if (profile == null)
                throw new InvalidOperationException(
                    $"找不到 profile '{name}'。可用：{string.Join(", ", all.Select(p => p.name))}");

            Validate(profile);
            return profile;
        }

        public static MvxBuildProfile[] LoadAll()
        {
            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"缺少 {FilePath}", FilePath);

            var file = JsonUtility.FromJson<MvxBuildProfilesFile>(File.ReadAllText(FilePath));
            if (file?.profiles == null || file.profiles.Length == 0)
                throw new InvalidOperationException($"{FilePath} 里没有 profile。");

            var dup = file.profiles
                .GroupBy(p => p.name, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToArray();

            if (dup.Length > 0)
                throw new InvalidOperationException($"profile 名称重复：{string.Join(", ", dup)}");

            return file.profiles;
        }

        private static void Validate(MvxBuildProfile p)
        {
            if (!Enum.TryParse<BuildTarget>(p.buildTarget, true, out _))
                throw new InvalidOperationException($"profile '{p.name}' 的 buildTarget 非法：{p.buildTarget}");

            var target = p.Target;
            if (target is BuildTarget.Android or BuildTarget.iOS
                && string.IsNullOrWhiteSpace(p.applicationIdentifier))
                throw new InvalidOperationException($"profile '{p.name}' 缺少 applicationIdentifier。");

            foreach (var tag in p.addressableTags ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(tag) || tag.Contains(';'))
                    continue;
                
                if (tag.Contains(';'))
                    throw new InvalidOperationException(
                        $"profile '{p.name}' 的 addressableTags 里有非法标签：'{tag}'。" +
                        "标签不能为空、不能包含分号（会被当成多个标签）。");
            }

            if (string.Equals(p.buildTarget, "Android", StringComparison.OrdinalIgnoreCase))
            {
                var expected = p.buildAppBundle ? "aab" : "apk";
                if (!string.IsNullOrEmpty(p.outputExtension) &&
                    !string.Equals(p.outputExtension, expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        $"profile '{p.name}' 的 outputExtension='{p.outputExtension}' 与 buildAppBundle={p.buildAppBundle} 不一致（应为 {expected}）。");
            }

            // 注意：这里不检查 Build Support，第一步不切平台，留给后续 Apply 再校验。
            
        }
    }
}
