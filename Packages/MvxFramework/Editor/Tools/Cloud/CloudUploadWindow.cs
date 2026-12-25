#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using MvxGame.Editor.Builder;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Cloud
{
    public sealed class CloudUploadWindow : EditorWindow
    {
        private CosUploadSettings _settings = null!;

        private Vector2 _scroll;
        private Vector2 _logScroll;
        private readonly List<string> _logs = new List<string>();
        private readonly List<string> _uploadedUrls = new List<string>();
        private readonly ConcurrentDictionary<string, long> _perFileBytes =
            new ConcurrentDictionary<string, long>(StringComparer.Ordinal);

        // IMGUI 快照：Layout 阶段刷新，Repaint 只读，保证一次绘制内控件数量不变
        private string[] _logSnapshot = Array.Empty<string>();
        private volatile bool _logsDirty = true;
        private bool _guiUploading;
        private bool _guiScanning;

        private CancellationTokenSource? _cts;
        private bool _uploading;
        private bool _scanning;
        private int _totalFiles;
        private int _finishedFiles;
        private int _failedFiles;
        private long _totalBytes;
        private long _uploadedBytes;
        private string _currentFile = string.Empty;
        private double _startTime;
        private double _nextHeartbeat;
        private long _lastHeartbeatBytes;

        [MenuItem(MvxEditorConstants.CloudUploadWindow)]
        private static void Open()
        {
            var window = GetWindow<CloudUploadWindow>(true, "腾讯云 CDN 上传", true);
            window.minSize = new Vector2(560f, 520f);
        }

        private void OnEnable() => _settings = CosUploadSettings.instance;

        private void OnDisable()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        private void Update()
        {
            if (!_uploading) return;

            Repaint();

            // 扫描阶段没有上传字节，心跳会误报“无进度”，直接跳过
            if (_scanning) return;

            var now = EditorApplication.timeSinceStartup;
            if (now < _nextHeartbeat) return;

            _nextHeartbeat = now + 10d;

            var uploaded = Interlocked.Read(ref _uploadedBytes);
            if (uploaded == _lastHeartbeatBytes)
            {
                AddLog($"[!!] 10 秒无进度：完成 {_finishedFiles}/{_totalFiles}，" +
                       $"已上传 {uploaded / 1024d / 1024d:F1} MB，可能卡在某个请求上");
            }

            _lastHeartbeatBytes = uploaded;
        }


        private void OnGUI()
        {
            if (Event.current.type == EventType.Layout)
                RefreshGuiSnapshot();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawSettings();
            EditorGUILayout.Space(10f);
            DrawUploadPanel();
            EditorGUILayout.Space(10f);
            DrawLogPanel();

            EditorGUILayout.EndScrollView();
        }

        /// <summary>
        /// 只在 Layout 阶段刷新：上传线程会并发写入 _logs，
        /// 若 Repaint 阶段重新取数组，控件数量就会与 Layout 不一致而抛 ArgumentException。
        /// </summary>
        private void RefreshGuiSnapshot()
        {
            lock (_logs) _logSnapshot = _logs.ToArray();
            _guiUploading = _uploading;
            _guiScanning = _scanning;

            if (_logsDirty)
            {
                _logsDirty = false;
                _logScroll.y = float.MaxValue;   // 跟随到最新日志
            }
        }

        private void DrawSettings()
        {
            EditorGUILayout.LabelField("COS 配置", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(_guiUploading))
            {
                _settings.SecretId = EditorGUILayout.TextField("SecretId", _settings.SecretId);
                _settings.SecretKey = EditorGUILayout.PasswordField("SecretKey", _settings.SecretKey);
                _settings.SecurityToken = EditorGUILayout.PasswordField("STS Token(可选)", _settings.SecurityToken);
                _settings.Bucket = EditorGUILayout.TextField("Bucket(含 APPID)", _settings.Bucket);
                _settings.Region = EditorGUILayout.TextField("Region", _settings.Region);
                _settings.Endpoint = EditorGUILayout.TextField("Endpoint(可选)", _settings.Endpoint);
                _settings.CdnDomain = EditorGUILayout.TextField("CDN 域名", _settings.CdnDomain);
                _settings.KeyPrefix = EditorGUILayout.TextField("远程前缀", _settings.KeyPrefix);
                _settings.Acl = EditorGUILayout.TextField("ACL(可选)", _settings.Acl);

                using (new EditorGUILayout.HorizontalScope())
                {
                    _settings.TimeoutSeconds = EditorGUILayout.IntField("超时(秒)", _settings.TimeoutSeconds);
                    _settings.MaxRetryCount = EditorGUILayout.IntField("重试", _settings.MaxRetryCount);
                    _settings.Concurrency = EditorGUILayout.IntSlider("并发", _settings.Concurrency, 1, 8);
                }

                _settings.Recursive = EditorGUILayout.Toggle("包含子目录", _settings.Recursive);
                _settings.ExcludeMetaFiles = EditorGUILayout.Toggle("忽略 .meta", _settings.ExcludeMetaFiles);

                using (new EditorGUI.DisabledScope(_settings.DiffUpload))
                    _settings.SkipExisting = EditorGUILayout.Toggle("跳过已存在对象", _settings.SkipExisting);

                _settings.DiffUpload = EditorGUILayout.Toggle("差量上传（只传变更）", _settings.DiffUpload);

                using (new EditorGUI.DisabledScope(!_settings.DiffUpload))
                    _settings.DeleteRemoteOrphans = EditorGUILayout.Toggle(
                        "删除远端多余对象", _settings.DeleteRemoteOrphans);
            }

            if (_settings.DiffUpload)
                EditorGUILayout.HelpBox(
                    "差量模式会先列出远端对象：大小不同 → 上传；大小相同 → 比对 MD5；"
                    + "ETag 为分块上传格式（含 '-'）时只按大小判断。\n"
                    + "「删除远端多余对象」是镜像语义，勾选后远端有、本地无的对象会被删除。",
                    MessageType.None);
        }

              private void DrawUploadPanel()
        {
            EditorGUILayout.LabelField("上传", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(_guiUploading))
                {
                    _settings.LocalDirectory = EditorGUILayout.TextField("本地目录", _settings.LocalDirectory);

                    if (GUILayout.Button("浏览…", GUILayout.Width(64f)))
                    {
                        var selected = EditorUtility.OpenFolderPanel(
                            "选择要上传的目录", _settings.LocalDirectory, string.Empty);
                        if (!string.IsNullOrEmpty(selected)) _settings.LocalDirectory = selected;
                    }
                }
            }

            if (_guiUploading)
            {
                var uploaded = Interlocked.Read(ref _uploadedBytes);

                float overall;
                string label;

                if (_guiScanning)
                {
                    overall = _totalFiles <= 0 ? 0f : (float)_finishedFiles / _totalFiles;
                    label = $"扫描远端差异 {_finishedFiles}/{_totalFiles}";
                }
                else
                {
                    overall = _totalBytes <= 0
                        ? 0f
                        : (float)((double)uploaded / _totalBytes);

                    label = $"{_finishedFiles}/{_totalFiles}  " +
                            $"{uploaded / 1024d / 1024d:F1}/{_totalBytes / 1024d / 1024d:F1} MB  " +
                            $"{Path.GetFileName(_currentFile)}";
                }

                var rect = EditorGUILayout.GetControlRect(false, 20f);
                EditorGUI.ProgressBar(rect, Mathf.Clamp01(overall), label);

                if (GUILayout.Button(_guiScanning ? "取消扫描" : "取消上传", GUILayout.Height(24f)))
                    _cts?.Cancel();
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("开始上传", GUILayout.Height(26f)))
                    _ = StartUploadAsync();

                using (new EditorGUI.DisabledScope(_uploadedUrls.Count == 0))
                {
                    if (GUILayout.Button("复制所有 URL", GUILayout.Height(26f), GUILayout.Width(120f)))
                        CopyUrls();
                }
            }
        }

        private void DrawLogPanel()
        {
            var success = _finishedFiles - _failedFiles;
            EditorGUILayout.LabelField($"日志（成功 {success}，失败 {_failedFiles}）", EditorStyles.boldLabel);

            _logScroll = EditorGUILayout.BeginScrollView(_logScroll, GUILayout.Height(200f));

            // 只读 Layout 阶段的快照，Repaint 时控件数量恒等于 Layout
            foreach (var line in _logSnapshot)
                EditorGUILayout.LabelField(line, EditorStyles.miniLabel);

            EditorGUILayout.EndScrollView();
        }

        private void CopyUrls()
        {
            string[] urls;
            lock (_uploadedUrls) urls = _uploadedUrls.ToArray();

            EditorGUIUtility.systemCopyBuffer = string.Join(Environment.NewLine, urls);
            AddLog($"已复制 {urls.Length} 条 URL 到剪贴板。");
        }

        private async Task StartUploadAsync()
        {
            if (_uploading) return;

            if (!Directory.Exists(_settings.LocalDirectory))
            {
                EditorUtility.DisplayDialog("提示", "请选择存在的本地目录。", "OK");
                return;
            }

            CosCloudOptions options;
            try
            {
                options = _settings.ToOptions();
                options.Validate();
            }
            catch (Exception ex)
            {
                EditorUtility.DisplayDialog("配置有误", ex.Message, "OK");
                return;
            }

            var files = Directory.GetFiles(
                    _settings.LocalDirectory,
                    "*",
                    _settings.Recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)
                .Where(path => !_settings.ExcludeMetaFiles ||
                               !path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (files.Length == 0)
            {
                EditorUtility.DisplayDialog("提示", "目录下没有可上传的文件。", "OK");
                return;
            }

            _settings.SaveSettings();

            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            var helper = new CosCloudFileHelper(options);
            var progress = new UploadProgress(this);
            var semaphore = new SemaphoreSlim(Math.Max(1, _settings.Concurrency));

            try
            {
                var toUpload = files;
                var orphans = new List<CloudRemoteObject>();

                // ── 差量：先列远端、比对出待上传与新旧差异 ──
                if (_settings.DiffUpload)
                {
                    BeginScan(files.Length);
                    AddLog($"差量扫描：本地 {files.Length} 个文件，远端前缀 '{(ListPrefix.Length == 0 ? "<整个 Bucket>" : ListPrefix)}'…");

                    // 用 StartNew + Unwrap 明确拿到 Task<DiffPlan>，避免 Task.Run 的重载歧义
                    var plan = await Task.Factory
                        .StartNew(() => ScanDiffAsync(helper, files, token), token,
                            TaskCreationOptions.DenyChildAttach, TaskScheduler.Default)
                        .Unwrap();

                    token.ThrowIfCancellationRequested();

                    AddLog($"差量结果：待上传 {plan.ToUpload.Length}，未变化 {plan.Unchanged}，" +
                           $"远端多余 {plan.Orphans.Count}。");

                    if (plan.ToUpload.Length == 0 &&
                        !(_settings.DeleteRemoteOrphans && plan.Orphans.Count > 0))
                    {
                        EditorUtility.DisplayDialog("差量上传", "远端已是最新，无需上传。", "OK");
                        return;
                    }

                    var message =
                        $"本地 {files.Length} 个，远端 {plan.RemoteCount} 个\n" +
                        $"待上传 {plan.ToUpload.Length} 个（新增 + 变更）\n" +
                        $"未变化 {plan.Unchanged} 个\n" +
                        $"远端多余 {plan.Orphans.Count} 个" +
                        (_settings.DeleteRemoteOrphans ? "（将删除）" : "（保留）");

                    if (ListPrefix.Length == 0)
                        message += "\n\n注意：远程前缀为空，本次作用于整个 Bucket。";
                    if (_settings.DeleteRemoteOrphans && plan.Orphans.Count > 0)
                        message += "\n\n注意：多余对象会被删除，且不可恢复。";

                    message += "\n\n是否继续？";

                    if (!EditorUtility.DisplayDialog("差量上传", message, "开始上传", "取消"))
                    {
                        AddLog("已取消差量上传。");
                        return;
                    }

                    toUpload = plan.ToUpload;
                    orphans = plan.Orphans;
                }

                ResetState(toUpload, clearLogs: !_settings.DiffUpload);
                AddLog(_settings.DiffUpload
                    ? $"开始上传 {toUpload.Length} 个文件，待删除 {orphans.Count} 个。"
                    : $"全量上传 {toUpload.Length} 个文件。");

                await Task.WhenAll(toUpload.Select(UploadOneAsync));

                var deleted = 0;
                if (_settings.DeleteRemoteOrphans && orphans.Count > 0 && !token.IsCancellationRequested)
                    deleted = await DeleteOrphansAsync(helper, orphans, semaphore, token);

                if (!token.IsCancellationRequested)
                {
                    var success = _finishedFiles - _failedFiles;
                    var deletedText = _settings.DeleteRemoteOrphans ? $"，删除 {deleted} 个" : string.Empty;

                    AddLog($"完成：成功 {success}，失败 {_failedFiles}{deletedText}，耗时 {Elapsed:F1}s。");
                    EditorUtility.DisplayDialog(
                        "上传完成",
                        $"成功 {success} 个，失败 {_failedFiles} 个{deletedText}，耗时 {Elapsed:F1}s。",
                        "OK");
                }
            }
            catch (OperationCanceledException)
            {
                AddLog("已取消。");
            }
            catch (Exception ex)
            {
                AddLog($"[ERROR] {ex}");
            }
            finally
            {
                _uploading = false;
                _scanning = false;
                semaphore.Dispose();
                _cts?.Dispose();
                _cts = null;
                Repaint();
            }
            async Task UploadOneAsync(string file)
            {
                await Task.Run(async () =>
                {
                    await semaphore.WaitAsync(token).ConfigureAwait(false);
                    try
                    {
                        var relative = MakeRelativePath(_settings.LocalDirectory, file);
                        var remoteKey = BuildRemoteKey(relative);

                        // 新增：标记开始上传，最后一条没有配对的 [>>] 就是卡住的文件
                        AddLog($"[>>] {remoteKey}  {new FileInfo(file).Length / 1024d:F0} KB");

                        if (_settings.SkipExisting &&
                            await helper.ExistsAsync(remoteKey, token).ConfigureAwait(false))
                        {
                            Interlocked.Add(ref _uploadedBytes, new FileInfo(file).Length);
                            Interlocked.Increment(ref _finishedFiles);
                            AddLog($"[SKIP] {remoteKey}");
                            return;
                        }

                        var result = await helper.UploadAsync(file, remoteKey, null, progress, token)
                            .ConfigureAwait(false);

                        lock (_uploadedUrls) _uploadedUrls.Add(result.Url);

                        Interlocked.Increment(ref _finishedFiles);
                        AddLog($"[OK]   {result.RemoteKey}  " +
                               $"{result.Bytes / 1024d:F0} KB / {result.Elapsed.TotalSeconds:F1}s");
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref _finishedFiles);
                        Interlocked.Increment(ref _failedFiles);
                        AddLog($"[FAIL] {file}: {ex.Message}");
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, token);
            }
        }

        /// <summary>远端前缀（带结尾 '/'），用于 ListObjects；远程前缀为空时返回空串。</summary>
        private string ListPrefix
        {
            get
            {
                var prefix = _settings.KeyPrefix?.Trim().Trim('/') ?? string.Empty;
                return prefix.Length == 0 ? string.Empty : prefix + "/";
            }
        }

        private string BuildRemoteKey(string relative)
        {
            var prefix = _settings.KeyPrefix?.Trim().Trim('/') ?? string.Empty;
            return prefix.Length == 0 ? relative : $"{prefix}/{relative}";
        }

        /// <summary>进入差量扫描阶段：界面切到进度条，只重置计数与日志。</summary>
        private void BeginScan(int totalFiles)
        {
            _uploading = true;
            _scanning = true;
            _totalFiles = totalFiles;
            _finishedFiles = 0;
            _failedFiles = 0;
            _totalBytes = 0;
            _uploadedBytes = 0;
            _currentFile = "列取远端对象…";
            _perFileBytes.Clear();

            lock (_logs) _logs.Clear();
            _logsDirty = true;

            lock (_uploadedUrls) _uploadedUrls.Clear();

            _startTime = EditorApplication.timeSinceStartup;
            _nextHeartbeat = _startTime + 10d;
            _lastHeartbeatBytes = 0;
        }

        private sealed class DiffPlan
        {
            public string[] ToUpload = Array.Empty<string>();
            public List<CloudRemoteObject> Orphans = new List<CloudRemoteObject>();
            public int Unchanged;
            public int RemoteCount;
        }

        /// <summary>
        /// 在后台线程执行：列远端 + 逐个比对。只更新计数，不调用任何 Unity API。
        /// </summary>
        private async Task<DiffPlan> ScanDiffAsync(
            CosCloudFileHelper helper, string[] localFiles, CancellationToken token)
        {
            var remoteList = await helper.ListObjectsAsync(ListPrefix, token);

            var remote = new Dictionary<string, CloudRemoteObject>(StringComparer.Ordinal);
            foreach (var obj in remoteList)
                remote[obj.Key] = obj;

            var toUpload = new List<string>();
            var localKeys = new HashSet<string>(StringComparer.Ordinal);
            var unchanged = 0;

            foreach (var file in localFiles)
            {
                token.ThrowIfCancellationRequested();

                var relative = MakeRelativePath(_settings.LocalDirectory, file);
                var key = BuildRemoteKey(relative);
                localKeys.Add(key);

                var size = new FileInfo(file).Length;

                if (!remote.TryGetValue(key, out var existing) || existing.Size != size)
                {
                    // 远端没有，或大小不同：直接上传，不需要读盘算哈希
                    toUpload.Add(file);
                }
                else if (existing.ETag != null && IsMd5Etag(existing.ETag))
                {
                    var md5 = ComputeMd5(file);
                    if (string.Equals(md5, existing.ETag, StringComparison.OrdinalIgnoreCase))
                        unchanged++;
                    else
                        toUpload.Add(file);
                }
                else
                {
                    // 分块上传的 ETag 形如 "xxx-3"，无法直接比 MD5，大小一致视为未变
                    unchanged++;
                }

                Interlocked.Increment(ref _finishedFiles);
            }

            var plan = new DiffPlan
            {
                ToUpload = toUpload.ToArray(),
                Unchanged = unchanged,
                RemoteCount = remote.Count,
            };

            var prefix = ListPrefix;
            var recursive = _settings.Recursive;

            foreach (var obj in remote.Values)
            {
                // 控制台/其他工具创建的目录占位对象，不参与差量与删除
                if (obj.Key.EndsWith("/", StringComparison.Ordinal))
                    continue;

                if (localKeys.Contains(obj.Key))
                    continue;

                // 非递归模式只看顶层，避免把子目录对象误判为多余
                if (!recursive)
                {
                    var remain = obj.Key.StartsWith(prefix, StringComparison.Ordinal)
                        ? obj.Key.Substring(prefix.Length)
                        : obj.Key;

                    if (remain.IndexOf('/') >= 0)
                        continue;
                }

                plan.Orphans.Add(obj);
            }

            return plan;
        }

        private async Task<int> DeleteOrphansAsync(
            CosCloudFileHelper helper,
            List<CloudRemoteObject> orphans,
            SemaphoreSlim semaphore,
            CancellationToken token)
        {
            var deleted = 0;
            AddLog($"开始删除远端多余对象 {orphans.Count} 个…");

            await Task.WhenAll(orphans.Select(async orphan =>
            {
                await semaphore.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    await helper.DeleteAsync(orphan.Key, token).ConfigureAwait(false);
                    Interlocked.Increment(ref deleted);
                    AddLog($"[DEL]  {orphan.Key}");
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    AddLog($"[DEL-FAIL] {orphan.Key}: {ex.Message}");
                }
                finally
                {
                    semaphore.Release();
                }
            }));

            return deleted;
        }

        private static bool IsMd5Etag(string etag)
            => etag.Length == 32 && etag.All(Uri.IsHexDigit);

        private static string ComputeMd5(string path)
        {
            using var md5 = MD5.Create();
            using var stream = File.OpenRead(path);
            return BitConverter.ToString(md5.ComputeHash(stream))
                .Replace("-", string.Empty)
                .ToLowerInvariant();
        }

        private void ResetState(string[] files, bool clearLogs = true)
        {
            _uploading = true;
            _scanning = false;
            _totalFiles = files.Length;
            _finishedFiles = 0;
            _failedFiles = 0;
            _totalBytes = files.Sum(path => new FileInfo(path).Length);
            _uploadedBytes = 0;
            _currentFile = string.Empty;
            _startTime = EditorApplication.timeSinceStartup;

            _perFileBytes.Clear();

            if (clearLogs)
            {
                lock (_logs) _logs.Clear();
                _logsDirty = true;
            }

            lock (_uploadedUrls) _uploadedUrls.Clear();
            
            _nextHeartbeat = EditorApplication.timeSinceStartup + 10d;
            _lastHeartbeatBytes = 0;
        }

        private double Elapsed => EditorApplication.timeSinceStartup - _startTime;

        private void AddLog(string message)
        {
            lock (_logs) _logs.Add(message);
            _logsDirty = true;
        }

        private void OnProgressReported(CloudUploadProgress progress)
        {
            if (progress.TotalBytes <= 0) return;

            var previous = _perFileBytes.GetValueOrDefault(progress.RemoteKey, 0L);
            if (progress.UploadedBytes > previous)
            {
                Interlocked.Add(ref _uploadedBytes, progress.UploadedBytes - previous);
                _perFileBytes[progress.RemoteKey] = progress.UploadedBytes;
            }

            _currentFile = progress.RemoteKey;
        }

        private static string MakeRelativePath(string root, string file)
        {
            var rootUri = new Uri(root.EndsWith("/") || root.EndsWith("\\")
                ? root
                : root + Path.DirectorySeparatorChar);

            var fileUri = new Uri(file);
            return Uri.UnescapeDataString(rootUri.MakeRelativeUri(fileUri).ToString()).Replace('\\', '/');
        }

        /// <summary>线程安全的进度接收器：只累加计数，界面在 Update 里重绘。</summary>
        private sealed class UploadProgress : IProgress<CloudUploadProgress>
        {
            private readonly CloudUploadWindow _window;

            public UploadProgress(CloudUploadWindow window) => _window = window;

            public void Report(CloudUploadProgress value) => _window.OnProgressReported(value);
        }
    }
}
