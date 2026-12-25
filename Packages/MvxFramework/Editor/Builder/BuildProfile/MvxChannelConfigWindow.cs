#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using MvxFramework.Runtime.Bootstrap;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 渠道配置窗口：读写 ProjectSettings/MvxBuildProfiles.json，
    /// 并把选中的 profile 写入 Assets/Resources/ClientConfig.json 供 Editor 自测。
    /// 登录方式在发包期固定，这里只负责填写与校验，不做任何运行期兜底。
    /// </summary>
    public sealed class MvxChannelConfigWindow : EditorWindow
    {
        private static readonly string[] LoginModeLabels = { "(未设置)", "Guest", "Quick" };

        private MvxBuildProfile[] _profiles = Array.Empty<MvxBuildProfile>();
        private string[] _names = Array.Empty<string>();
        private int _index;
        private Vector2 _scroll;

        private string _environment = "develop";
        private string _channel = "official";
        private string _appVersion = "1.0.0";
        private string _status = "";
        private MessageType _statusType = MessageType.Info;

        [MenuItem(MvxEditorConstants.ChannelConfigWindow, false, 200)]
        private static void Open()
        {
            var window = GetWindow<MvxChannelConfigWindow>(true, "构建渠道配置", true);
            window.minSize = new Vector2(620f, 680f);
        }

        private void OnEnable() => Reload();

        private void Reload()
        {
            try
            {
                _profiles = MvxBuildProfileProvider.LoadAll();
                _status = "";
                _statusType = MessageType.Info;
            }
            catch (Exception ex)
            {
                _profiles = Array.Empty<MvxBuildProfile>();
                _status = $"读取 {MvxBuildProfileProvider.FilePath} 失败：{ex.Message}";
                _statusType = MessageType.Error;
            }

            _names = _profiles.Select(p => p.name).ToArray();
            _index = _names.Length == 0 ? 0 : Mathf.Clamp(_index, 0, _names.Length - 1);

            var cfg = ReadClientConfig();
            if (cfg != null)
            {
                if (!string.IsNullOrWhiteSpace(cfg.environment)) _environment = cfg.environment;
                if (!string.IsNullOrWhiteSpace(cfg.appVersion))  _appVersion  = cfg.appVersion;
            }

            // Channel 跟随 profile，不沿用 ClientConfig 里的旧值
            if (_profiles.Length > 0)
                _channel = _profiles[_index].name;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("构建渠道配置", EditorStyles.boldLabel);

            if (_names.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    $"未读到 profile：{MvxBuildProfileProvider.FilePath}\n{_status}",
                    MessageType.Error);
                if (GUILayout.Button("重新加载")) Reload();
                return;
            }

            int newIndex = EditorGUILayout.Popup("Profile", _index, _names);
            if (newIndex != _index)
            {
                _index = newIndex;
                _channel = _profiles[_index].name;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawProfile(_profiles[_index]);
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            _environment = EditorGUILayout.TextField("Environment", _environment);
            _channel     = EditorGUILayout.TextField("Channel", _channel);
            _appVersion  = EditorGUILayout.TextField("App Version", _appVersion);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("保存 JSON"))           Save();
                if (GUILayout.Button("校验全部"))            ValidateAll();
                if (GUILayout.Button("应用到 ClientConfig")) ApplyToClientConfig();
                if (GUILayout.Button("重新加载"))            Reload();
            }

            if (!string.IsNullOrEmpty(_status))
                EditorGUILayout.HelpBox(_status, _statusType);
        }

        private void DrawProfile(MvxBuildProfile p)
        {
            p.name                  = EditorGUILayout.TextField("Name", p.name);
            p.appName               = EditorGUILayout.TextField("App Name", p.appName);
            p.buildTarget           = EditorGUILayout.TextField("Build Target", p.buildTarget);
            p.applicationIdentifier = EditorGUILayout.TextField("Application Id", p.applicationIdentifier);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("登录 / 连接", EditorStyles.boldLabel);

            int modeIndex = p.loginMode switch
            {
                "Guest" => 1,
                "Quick" => 2,
                _       => 0,
            };

            int newMode = EditorGUILayout.Popup("Login Mode", modeIndex, LoginModeLabels);
            if (newMode != modeIndex)
                p.loginMode = newMode == 0 ? "" : LoginModeLabels[newMode];

            p.loginHostService = EditorGUILayout.TextField("Login Host", p.loginHostService);

            using (new EditorGUILayout.HorizontalScope())
            {
                p.loginPathTemplate = EditorGUILayout.TextField("Login Path", p.loginPathTemplate);

                if (GUILayout.Button("自动", GUILayout.Width(48)))
                {
                    p.loginPathTemplate =
                        string.Equals(p.loginMode, "Quick", StringComparison.OrdinalIgnoreCase)
                            ? "login/quick"
                            : "login/guest";
                }
            }

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.TextField("实际登录端点", BuildEndpointPreview(p));

            p.gameHostService  = EditorGUILayout.TextField("Game Host", p.gameHostService);
            p.gamePathTemplate = EditorGUILayout.TextField("Game Path", p.gamePathTemplate);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Define Symbols", EditorStyles.boldLabel);

            p.defineSymbols ??= Array.Empty<string>();

            for (int i = 0; i < p.defineSymbols.Length; i++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    p.defineSymbols[i] = EditorGUILayout.TextField($"  [{i}]", p.defineSymbols[i]);

                    if (GUILayout.Button("×", GUILayout.Width(24)))
                    {
                        var list = p.defineSymbols.ToList();
                        list.RemoveAt(i);
                        p.defineSymbols = list.ToArray();
                        break;
                    }
                }
            }

            if (GUILayout.Button("添加 Symbol"))
            {
                var list = p.defineSymbols.ToList();
                list.Add("");
                p.defineSymbols = list.ToArray();
            }

            EditorGUILayout.Space();

            if (IsLoginProfileComplete(p, out string error))
                EditorGUILayout.HelpBox("当前 profile 登录配置完整", MessageType.Info);
            else
                EditorGUILayout.HelpBox(error, MessageType.Warning);
        }

        private void Save()
        {
            try
            {
                var file = new MvxBuildProfilesFile { profiles = _profiles };

                File.WriteAllText(
                    MvxBuildProfileProvider.FilePath,
                    JsonUtility.ToJson(file, true),
                    new UTF8Encoding(false));

                _names = _profiles.Select(p => p.name).ToArray();
                if (_names.Length > 0)
                    _index = Mathf.Clamp(_index, 0, _names.Length - 1);

                int incomplete = _profiles.Count(p => !IsLoginProfileComplete(p, out _));

                if (incomplete == 0)
                {
                    _status = "已保存，全部 profile 登录配置完整";
                    _statusType = MessageType.Info;
                }
                else
                {
                    _status = $"已保存，{incomplete} 个 profile 登录配置未完成（打包时会被拦下）";
                    _statusType = MessageType.Warning;
                }
            }
            catch (Exception ex)
            {
                _status = $"保存失败：{ex.Message}";
                _statusType = MessageType.Error;
            }
        }

        private void ValidateAll()
        {
            var errors = new List<string>();

            foreach (var p in _profiles)
            {
                if (!IsLoginProfileComplete(p, out string error))
                    errors.Add(error);
            }

            if (errors.Count == 0)
            {
                _status = "全部 profile 校验通过";
                _statusType = MessageType.Info;
            }
            else
            {
                _status = string.Join("\n", errors);
                _statusType = MessageType.Error;
            }
        }

        private void ApplyToClientConfig()
        {
            try
            {
                var p = _profiles[_index];
                MvxBatchValidator.EnsureLoginProfile(p);

                MvxClientConfigWriter.Apply(p, _environment, _channel, _appVersion);

                _status = $"已应用到 {MvxClientConfigWriter.ClientConfigPath}";
                _statusType = MessageType.Info;
            }
            catch (Exception ex)
            {
                _status = $"应用失败：{ex.Message}";
                _statusType = MessageType.Error;
            }
        }

        private static string BuildEndpointPreview(MvxBuildProfile p)
        {
            if (string.IsNullOrWhiteSpace(p.loginHostService) ||
                string.IsNullOrWhiteSpace(p.loginPathTemplate))
            {
                return "(未配置)";
            }

            return $"{p.loginHostService.TrimEnd('/')}/{p.loginPathTemplate.TrimStart('/')}";
        }

        private static bool IsLoginProfileComplete(MvxBuildProfile p, out string error)
        {
            try
            {
                MvxBatchValidator.EnsureLoginProfile(p);
                error = "";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static MvxClientConfig? ReadClientConfig()
        {
            if (!File.Exists(MvxClientConfigWriter.ClientConfigPath))
                return null;

            try
            {
                return JsonUtility.FromJson<MvxClientConfig>(
                    File.ReadAllText(MvxClientConfigWriter.ClientConfigPath));
            }
            catch
            {
                return null;
            }
        }
    }
}
