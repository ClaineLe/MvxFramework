using System;

namespace MvxGame.Editor.Builder
{
    public sealed class MvxBatchCommandArgs
    {
        public const string CommandDev = "-dev";
        public const string CommandVersion = "-app-version";
        public const string CommandOutput = "-output";
        public const string CommandDeploy = "-deploy";
        public const string CommandChannel = "-channel";
        public const string CommandEnv = "-env";
        public const string CommandSkipRes = "-skip-res";
        public const string CommandResPackage = "-res-package";
        public const string CommandProfile = "-profile";

        public bool Development { get; private set; }
        public string Version { get; private set; }
        public string Output { get; private set; }
        public string Deploy { get; private set; }
        public string Channel { get; private set; }
        public string Environment { get; private set; }
        public bool SkipRes { get; private set; }
        public string ResPackage { get; private set; } = "RootPackage";
        
        public string Profile { get; private set; }

        public static MvxBatchCommandArgs ReadCurrentArgs(string[] args)
        {
            var result = new MvxBatchCommandArgs();
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case CommandDev: result.Development = true; break;
                    case CommandSkipRes: result.SkipRes = true; break;
                    case CommandVersion: result.Version = Next(args, ref i); break;
                    case CommandOutput: result.Output = Next(args, ref i); break;
                    case CommandDeploy: result.Deploy = Next(args, ref i); break;
                    case CommandChannel: result.Channel = Next(args, ref i); break;
                    case CommandEnv: result.Environment = Next(args, ref i); break;
                    case CommandResPackage: result.ResPackage = Next(args, ref i); break;
                    case CommandProfile: result.Profile = Next(args, ref i); break;
                }
            }

            return result;
        }

        /// <summary>
        /// 编辑器窗口用：直接构造参数，不走命令行解析。
        /// version 为空时传 null，交给 BuildCore 自动递增 / 时间戳。
        /// </summary>
        public static MvxBatchCommandArgs CreateForPatch(
            string environment,
            string channel,
            string deploy,
            string resPackage,
            string version,
            bool development)
        {
            return new MvxBatchCommandArgs
            {
                Environment = environment,
                Channel = channel,
                Deploy = deploy,
                ResPackage = string.IsNullOrWhiteSpace(resPackage) ? "RootPackage" : resPackage.Trim(),
                Version = string.IsNullOrWhiteSpace(version) ? null : version.Trim(),
                Development = development,
            };
        }
        
        private static string Next(string[] args, ref int i)
        {
            if (i + 1 >= args.Length) return null;
            var value = args[i + 1];
            if (value.StartsWith("-", StringComparison.Ordinal)) return null;
            i++;
            return value;
        }
    }
}