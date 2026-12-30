namespace MvxFramework.Runtime.Localization
{
    /// <summary>
    /// MvxFramework 内置本地化 key（Resources/Localization.csv）。
    /// 框架代码中不要再直接写 "boot.*" 字符串。
    /// 注释中的文案取自 CSV 的 zh_CN 列，占位符以 {0}/{1}/{2} 表示。
    /// </summary>
    public static class MvxL10n
    {
        // ── 引导步骤名称（IMvxBootstrapStep.Name，用于进度文案） ──

        /// <summary>加载后台引导配置文件</summary>
        public const string StepBackendConfig = "boot.step.backend_config";

        /// <summary>版本校验</summary>
        public const string StepAppVersion = "boot.step.app_version";

        /// <summary>资源包初始化</summary>
        public const string StepYooAssets = "boot.step.yoo_assets";

        /// <summary>资源热更</summary>
        public const string StepUpdate = "boot.step.update";

        /// <summary>加载程序集</summary>
        public const string StepAssembly = "boot.step.assembly";

        /// <summary>补充 AOT 元数据</summary>
        public const string StepAotMetadata = "boot.step.aot_metadata";

        /// <summary>启动宿主</summary>
        public const string StepStartHost = "boot.step.start_host";

        /// <summary>初始化…</summary>
        public const string StepInitialize = "boot.step.initialize_step";

        // ── 引导进度（bootstrapView.SetProgress） ──

        /// <summary>正在创建宿主...</summary>
        public const string ProgressCreatingHost = "boot.progress.creating_host";

        /// <summary>宿主初始化...</summary>
        public const string ProgressHostInit = "boot.progress.host_init";

        /// <summary>获取后台配置中...</summary>
        public const string ProgressLoadingBackendConfig = "boot.progress.loading_backend_config";

        /// <summary>资源更新完成</summary>
        public const string ProgressUpdateDone = "boot.progress.update_done";

        // ── 引导内容（引导界面的 SetContent 文本） ──

        /// <summary>加载热更程序集：{0}（0=程序集名）</summary>
        public const string ContentLoadingAssembly = "boot.content.loading_assembly";

        /// <summary>补充元数据：{0}（0=程序集名）</summary>
        public const string ContentLoadingMetadata = "boot.content.loading_metadata";

        // ── 资源更新确认 ──

        /// <summary>资源更新</summary>
        public const string UpdateTitle = "boot.update.title";

        /// <summary>将更新 {0} 个资源，总大小 {1:F2} MB\n\n更新版本：{2}</summary>
        public const string UpdateMessage = "boot.update.message";

        /// <summary>确认</summary>
        public const string CommonConfirm = "boot.common.confirm";

        /// <summary>取消</summary>
        public const string CommonCancel = "boot.common.cancel";

        /// <summary>退出</summary>
        public const string CommonExit = "boot.common.exit";

        /// <summary>重试</summary>
        public const string CommonRetry = "boot.common.retry";

        // ── 强更提示 ──

        /// <summary>当前版本 {0} 已不受支持，请更新到 {1} 或更高版本后重新进入。</summary>
        public const string VersionMsgUpdate = "boot.version.msg_update";

        /// <summary>当前版本 {0} 已不受支持，请前往应用商店下载最新版本后重新进入。</summary>
        public const string VersionMsgStore = "boot.version.msg_store";

        /// <summary>刷新页面</summary>
        public const string VersionBtnRefresh = "boot.version.btn_refresh";

        /// <summary>去更新</summary>
        public const string VersionBtnUpdate = "boot.version.btn_update";

        // ── 引导失败 ──

        /// <summary>启动失败</summary>
        public const string FailedTitle = "boot.failed.title";

        /// <summary>「{0}」阶段失败\n{1}（0=步骤名，1=异常信息）</summary>
        public const string FailedDetail = "boot.failed.detail";

        // ── YooAsset 操作名称（OperationName） ──

        /// <summary>请求资源版本</summary>
        public const string TextReqVersion = "boot.text.req_version";

        /// <summary>加载资源清单</summary>
        public const string TextLoadManifest = "boot.text.load_manifest";

        /// <summary>初始化资源包</summary>
        public const string TextInitPackage = "boot.text.init_package";
        
        /// <summary>加载配置</summary>
        public const string ProgressLoadingConfig = "boot.progress.loading_config";

        /// <summary>加载视图</summary>
        public const string ProgressLoadingViews = "boot.progress.loading_views";

        /// <summary>加载核心服务</summary>
        public const string ProgressLoadingCoreServices = "boot.progress.loading_core_services";

        /// <summary>加载业务服务</summary>
        public const string ProgressLoadingBusinessServices = "boot.progress.loading_business_services";

        /// <summary>数值配置：[{0}/{1}]</summary>
        public const string ProgressLoadingTables = "boot.progress.loading_tables";

        /// <summary>本地化：[{0}/{1}]</summary>
        public const string ProgressLoadingLocalization = "boot.progress.loading_localization";

    }
}
