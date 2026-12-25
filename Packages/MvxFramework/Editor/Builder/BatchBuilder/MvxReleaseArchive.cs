using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using YooAsset;
using Debug = UnityEngine.Debug;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 发布归档：只保留清单三件套 + 发布记录，不复制 bundle（内容寻址，桶里已有且永不覆盖）。
    /// </summary>
    public static class MvxReleaseArchive
    {
        private const string LogTag = "[Archive]";

        public const string DefaultBackupRoot = "E:/mvx-backup";

        [Serializable]
        private sealed class ReleaseRecord
        {
            public string packageName;
            public string channel;
            public string environment;
            public string platform;
            public string buildTarget;
            public bool development;
            public string version;
            public string builtAt;
            public string unity;
            public string gitCommit;
            public string sourceDir;
            public string deployDir;
            public string manifestHash;
            public long manifestBytesSize;
            public int bundleCount;
            public long bundleBytes;
        }

        public static string Archive(
            string sourceDir,
            string deployDir,
            string channel,
            string environment,
            string platform,
            BuildTarget buildTarget,
            string version,
            bool development,
            string packageName = MvxAssetBundleBuilder.RootPackageName,
            string backupRoot = DefaultBackupRoot)
        {
            var versionName  = YooAssetConfiguration.GetPackageVersionFileName(packageName);
            var hashName     = YooAssetConfiguration.GetPackageHashFileName(packageName, version);
            var manifestName = YooAssetConfiguration.GetManifestBinaryFileName(packageName, version);

            var files = new[] { versionName, hashName, manifestName };
            foreach (var name in files)
            {
                var path = Path.Combine(sourceDir, name);
                if (!File.Exists(path))
                    throw new FileNotFoundException($"归档失败，缺少清单文件：{name}", path);
            }

            var targetDir = Path.Combine(
                Path.GetFullPath(backupRoot), channel, environment, platform, packageName, version);
            
            Directory.CreateDirectory(targetDir);

            foreach (var name in files)
                File.Copy(Path.Combine(sourceDir, name), Path.Combine(targetDir, name), true);

            long bundleBytes = 0;
            int bundleCount = 0;
            foreach (var pattern in new[] { "*.bundle", "*.rawfile" })
            {
                foreach (var file in Directory.EnumerateFiles(sourceDir, pattern, SearchOption.TopDirectoryOnly))
                {
                    bundleBytes += new FileInfo(file).Length;
                    bundleCount++;
                }
            }

            var record = new ReleaseRecord
            {
                packageName = packageName,
                channel = channel,
                environment = environment,
                platform = platform,
                buildTarget = buildTarget.ToString(),
                development = development,
                version = version,
                builtAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                unity = Application.unityVersion,
                gitCommit = TryGetGitCommit(),
                sourceDir = sourceDir.Replace('\\', '/'),
                deployDir = deployDir.Replace('\\', '/'),
                manifestHash = ReadTextOrEmpty(Path.Combine(sourceDir, hashName)),
                manifestBytesSize = new FileInfo(Path.Combine(sourceDir, manifestName)).Length,
                bundleCount = bundleCount,
                bundleBytes = bundleBytes,
            };

            var recordPath = Path.Combine(targetDir, "release.json");
            File.WriteAllText(recordPath, JsonUtility.ToJson(record, true), new UTF8Encoding(false));

            Debug.Log($"{LogTag} 已归档：{targetDir}");
            Debug.Log($"{LogTag} version={version}, bundle={bundleCount} 个 / " +
                      $"{bundleBytes / 1024f / 1024f:F2} MB, manifestHash={record.manifestHash}");

            return recordPath;
        }

        private static string ReadTextOrEmpty(string path)
        {
            try { return File.ReadAllText(path).Trim(); }
            catch { return string.Empty; }
        }

        private static string TryGetGitCommit()
        {
            try
            {
                var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
                var psi = new ProcessStartInfo("git", "rev-parse --short HEAD")
                {
                    WorkingDirectory = projectRoot,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                using var process = Process.Start(psi);
                if (process == null) return null;

                var output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit(2000);

                return process.ExitCode == 0 ? output : null;
            }
            catch
            {
                return null;    // 归档不能因为拿不到 git 信息而失败
            }
        }
    }
}
