# MvxFramework 框架设计 Review 与优化方案

> 日期：2026-12-26
> 范围：`Packages/MvxFramework`（Runtime + Editor）核心链路，重点覆盖 Host/DI、Bootstrap 流水线、视图栈与 Presenter、绑定、异步模型、插件体系。
> 说明：本文基于 ask 模式的只读 review，除特别说明外不改动现有代码；代码块为建议草案。

---

## 一、总体评价

框架的核心抽象方向是清晰的、可以成立的：

- **引擎层与平台层分离意图明确**：`MvxCross.*` 抽象（`IMvxVisualNode`、`IMvxEngineViewStack`、`MvxEngineViewPresenter`）与 `MvxFramework.Runtime.*` 的 Unity 实现分目录组织；内部能力用显式接口 `IMvxEngineStackOperations` 收起来，对外只暴露只读面，边界设计合理。
- **“声明 → 装配 → 导航”三阶段把隐式副作用显式化**：`IMvxEngineViewRegistration` 延迟注册，`MvxUnityHost.Assemble()` 统一执行；`MvxUnityBindingValidator` 只校验注册描述、不解析实例，避免了“解析即扫描”的 DI 工厂副作用。
- **可见性用不变量收敛**：`MvxEngineViewStack.DeriveVisibility` + `ReconcileAsync` 用声明式规则代替历史状态判断，简单、幂等、可推理。
- **帧驱动异步**：`MvxAwaitable` 系列不依赖线程/Timer，适配 WebGL 单线程。

主要设计级改进方向集中在四点：**装配模型收口、生命周期状态机化、消除服务定位器、异步/线程模型统一**。

---

## 二、设计层面问题与优化方案

以下按“现状问题 → 推荐方案 → 代码草案 → 迁移成本”展开。

### 1. 配置来源分散，缺少单一“装配真相”

**现状问题**

启动参数散落在四处：

- `MvxBootstrapHost` 的 Inspector 字段：`rootPackageName`、`resourcePlayMode`、`appEntryTypeFullName`、`assemblyNames`、`tableAssemblyName`、`buildInLocalization`、`fpsDisplay`、`targetFrameRate`；
- 业务 `IMvxUnityAppEntry`：`Layers`、`ViewAssemblyNames`、`ConfigureMvxCore`、`ConfigureServices`；
- `MvxClientConfig`（JSON，远端可热更）；
- `MvxUnitySettings`（代码）。

此外存在重复与硬编码：`tableAssemblyName` 要从 Inspector 手工写入 `MvxUnitySettings`；`YooAssetsBootstrapStep` 超时（30s）、`BootstrapView` 资源名是字面量；`appEntryTypeFullName` / `assemblyNames` 是纯字符串，拼错无法在编译期发现。

**根因**：没有明确区分“本地固化配置”“远端可热更配置”“运行时行为开关”，也没有单一装配入口。

**推荐方案**

引入单一启动配置资产 `MvxBootConfig`（ScriptableObject，AOT 侧），并明确三层职责：

| 层 | 内容 | 特性 |
|---|---|---|
| 本地 Boot（`MvxBootConfig` 资产） | packageName、playMode、appEntryType、热更程序集列表、table 程序集、内置本地化、FPS/帧率、超时、BootstrapView 资源名 | 随包固化，编辑器可校验 |
| 远端 Client（`MvxClientConfig` JSON） | 语言列表、资源地址、版本指针等 | 可热更，运行时拉取 |
| 运行时行为（`MvxUnitySettings`） | 绑定校验、同步上下文标志等框架开关 | 由 Boot 配置派生，不再承载业务参数 |

- `MvxBootstrapHost` 只保留 `uiRoot`（场景引用）与 `config`（资产引用）；平台相关的 playMode 覆写逻辑仍在 `Awake` 保留。
- `AppEntry` 继续负责“应用形态”（Layers / ViewAssemblyNames / ConfigureServices）；`MvxBootConfig` 负责“加载它所需的前置信息”。
- `tableAssemblyName` 改为 `config.CreateSettings()` 时写入 `MvxUnitySettings`，消除双来源。
- 编辑器层对 `appEntryTypeFullName`、`hotAssemblyNames`、`tableAssemblyName` 做编辑期校验。

**代码草案**

```csharp
[CreateAssetMenu(menuName = "Mvx/Boot Config")]
public sealed class MvxBootConfig : ScriptableObject
{
    [Header("App Entry")]
    [Tooltip("实现了 IMvxUnityAppEntry 的类型全名")]
    public string appEntryTypeFullName = "";
    [Tooltip("热更程序集名（按加载顺序）")]
    public string[] hotAssemblyNames = Array.Empty<string>();
    public string tableAssemblyName = "";

    [Header("Resource")]
    public string rootPackageName = "";
    public EPlayMode resourcePlayMode;
    public int resourceInitTimeoutSeconds = 30;
    public string bootstrapViewResource = "BootstrapView";
    public TextAsset buildInLocalization;

    [Header("Runtime")]
    public bool fpsDisplay = true;
    public int targetFrameRate = 30;

    public MvxUnitySettings CreateSettings() => new()
    {
        TableAssemblyName = tableAssemblyName ?? string.Empty,
        // EnableBindingValidation / ContinueOnCapturedContext 按平台默认值保留
    };
}
```

```csharp
public sealed class MvxBootstrapHost : MonoBehaviour
{
    [SerializeField] private Transform? uiRoot;
    [SerializeField] private MvxBootConfig? config;
    // BuildRunner 全部从 config 读取，不再散落字段与字面量
}
```

**迁移成本**：中等。需把 8 个 Inspector 字段搬进资产、`BuildRunner` 改读 `config`；业务 `GameEntry` 基本不动。收益是启动参数只有一处真相，且有编辑期校验。

---

### 2. 启动顺序固定（已确认，无需改动）

启动步骤的顺序固定（BackendConfig → AppVersion → YooAssets → Update → Assembly → AOTMetadata → StartHost → Initialize），是有意设计，不属于问题，**保持现状**。

---

### 3. 叶子组件里的服务定位器

**现状问题**

`MvxHost.Current?.Services` 出现在约 14 处：`MvxImage`、`MvxText`、`MvxButton`、`MvxImageSpriteTargetBinding`、`MvxViewModelHelper`、`MvxModalMaskViewModel`、Bootstrap 步骤等。

危害不止是“代码不优雅”，而是**缓存了错误实例**：

- `MvxImage` 有 `_resolved` 布尔值，热重启后宿主换了实例，它仍认为已解析到旧容器中的服务；
- `MvxViewModelHelper` 用 `static readonly Lazy<...>`，永远指向第一次的容器，热重启后直接失效；
- `MvxImageSpriteTargetBinding` 是 DI 注册的工厂产出的，本可构造注入；
- `MvxModalMaskViewModel` 由 DI 容器创建，也能构造注入 `IMvxNavigationService`。

**推荐方案（分三层，按收益从高到低）**

① **绑定目标 / 工厂改为构造注入**

`MvxUnityTargetBindingsConfigurator` 是 DI 单例，可直接接收 `IServiceProvider`，在注册工厂的 lambda 中注入依赖：

```csharp
public sealed class MvxUnityTargetBindingsConfigurator : IConfigureMvxTargetBindings
{
    private readonly IServiceProvider _services;
    public MvxUnityTargetBindingsConfigurator(IServiceProvider services) => _services = services;

    public void Register(IMvxTargetBindingFactoryRegistry registry)
    {
        registry.RegisterCustomBindingFactory<MvxImage>(
            MvxUnityPropertyBinding.MvxImage_SpriteName,
            image => new MvxImageSpriteTargetBinding(
                image, _services.GetRequiredService<IMvxSpriteLoader>()));
    }
}
```

`MvxImageSpriteTargetBinding` 删除 `Sprites` 懒解析属性，改为构造入参。`MvxModalMaskViewModel` 通过构造函数注入 `IMvxNavigationService`。

② **MonoBehaviour 组件：收敛为受控入口**

MonoBehaviour 由 Unity 创建，无法构造注入，但可把静态 `MvxHost.Current` 收敛到一个带生命周期的入口：

```csharp
public static class MvxRuntimeServices
{
    private static IServiceProvider? _services;
    private static int _generation;

    public static int Generation => _generation;
    public static bool IsReady => _services != null;
    public static T? GetService<T>() where T : class => _services?.GetService<T>();
    public static T GetRequiredService<T>() where T : class =>
        _services?.GetRequiredService<T>()
        ?? throw new InvalidOperationException($"Host 未就绪或未注册 {typeof(T).Name}");

    internal static void Install(IServiceProvider sp) { _services = sp; _generation++; }
    internal static void Uninstall(IServiceProvider sp)
    {
        if (ReferenceEquals(_services, sp)) { _services = null; _generation++; }
    }
}
```

`MvxUnityHost` 构造时 `Install`、`Dispose` 时 `Uninstall`。组件保存上次解析时的 `_generation`，不一致就重新解析：

```csharp
if (_servicesGeneration == MvxRuntimeServices.Generation && _spriteLoader != null) return true;
_spriteLoader = MvxRuntimeServices.GetService<IMvxSpriteLoader>();
_languageService = MvxRuntimeServices.GetService<IMvxLanguageService>();
_servicesGeneration = MvxRuntimeServices.Generation;
return _spriteLoader != null && _languageService != null;
```

同时删除 `MvxViewModelHelper` 的 static Lazy，改为每次从入口解析（或由调用方注入 loader），避免热重启拿到旧容器。

③（可选，后续演进）**视图创建时主动注入**

`MvxUnityEngineViewCreator` 已由 DI 创建，可保存 `IServiceProvider`；在 `OnViewDidLoad` 前遍历节点，对实现 `IMvxServiceConsumer` 的组件调用 `Inject(services)`。这样由框架创建的视图完全不需要定位器，只有场景预置对象回退到 ②。可与第 4 点的“子视图创建事务”合并实现。

**迁移成本**：① 低（改 2 个类）；② 中（替换 14 处 + 处理热重启缓存）；③ 中偏高。建议先做 ①②。

---

### 4. 三条视图创建路径不统一

**现状问题**

需要先分清两种不同关系：

- **槽子视图（ViewStack）**：`ShowChildView` → 创建 → `PushAsync` 压栈，由 Presenter 管导航语义。
- **嵌套子视图（Nested）**：遮罩、静态内嵌、列表项，都是“挂在宿主节点上、生命周期跟随宿主”，却分别由 3 处手写：
  - `MvxNestedViewBinding.To`：`new TView()` → `AttachVisualNode` → 设 VM/Parent → `ViewDidLoad` → `AddNestedView`；
  - `MvxViewBindingSet.BindNestedViewList`：克隆模板后重复同一套；
  - `MvxUnityViewPresenter.SetupModalMask`：`LoadViewModel` → `CreateViewAsync` → `AttachTo` → `AddNestedView`。

同一装配顺序被抄了三份，且都缺少失败回滚。

**推荐方案**

把“嵌套子视图装配”封装成事务型工厂，三处统一调用，放在引擎层（不改 Presenter 语义），由 Creator 实现：

```csharp
public interface IMvxEngineChildViewFactory
{
    /// <summary>把已有节点“认领”为一个嵌套子视图；失败自动回滚。</summary>
    TView Attach<TView>(
        IMvxEngineView host,
        IMvxViewModel hostViewModel,
        IMvxViewModel childViewModel,
        IMvxVisualNode node,
        bool disposeNodeOnRollback)
        where TView : MvxEngineView, IMvxNestedEngineView, new();

    /// <summary>克隆模板节点并挂到 container，再走 Attach。</summary>
    TView AttachFromTemplate<TView>(
        IMvxEngineView host,
        IMvxViewModel hostViewModel,
        IMvxViewModel childViewModel,
        IMvxVisualNode template,
        IMvxVisualNode container)
        where TView : MvxEngineView, IMvxNestedEngineView, new();
}
```

实现里的固定顺序与回滚：

```csharp
public TView Attach<TView>(...)
{
    if (host is null) throw new ArgumentNullException(nameof(host));
    if (node is null) throw new ArgumentNullException(nameof(node));

    var view = new TView();
    try
    {
        view.AttachVisualNode(node);
        view.ParentView = host;
        view.ViewModel = childViewModel;
        if (childViewModel is IMvxNestedEngineViewModel nestedVm)
            nestedVm.ParentViewModel = hostViewModel;
        view.ViewDidLoad();
        host.AddNestedView(view);
        return view;
    }
    catch
    {
        try { view.ViewDidDispose(); } catch { }
        view.AttachVisualNode(null);
        if (disposeNodeOnRollback) node.Dispose();
        throw;
    }
}
```

调用端收口：

- `MvxNestedViewBinding.To` → `factory.Attach<TView>(_host, hostVm, childVm, node, disposeNodeOnRollback: false)`；
- `BindNestedViewList` → 循环内 `factory.AttachFromTemplate<TView>(...)`；
- `SetupModalMask` → 遮罩用 `Attach` 重载（或把 `CreateViewAsync` 的“创建”与 `Attach` 组合），统一 `AttachTo / AddNestedView / 失败销毁`。

顺带解决：`new TView()` 绕过 DI 的问题；将来加分帧、对象池、服务注入只改工厂一处。`ShowRootView` 里 `onCreated` 的 `SetupModalMask` 钩子可保留，但内部改调工厂。

**迁移成本**：中等。新增 1 个接口 + 实现，改 3 个调用点。收益是装配顺序、失败回滚、嵌套登记成为不变量，而不是三分拷贝。

---

### 5. 两套异步模型并存，边界未写清

**现状问题**

`MvxAwaitable` 的意义是“帧驱动、不依赖线程/上下文、可取消”，但启动链路与 YooAsset 封装里仍有 10 处 `Task.Yield()` 轮询（`MvxBootstrapUtil`、`MvxBootstrapRunner`、`YooAssetLoader`、`YooAssetSceneService`、`MvxBootstrapHost`、`UpdateBootstrapStep`）。两套模型各自为政，且 `Task.Yield()` 依赖 Unity `SynchronizationContext`，与 `MvxUnitySettings.ContinueOnCapturedContext` 耦合。

**推荐方案**

先定明确规则，再按规则统一：

| 场景 | 用什么 |
|---|---|
| 等帧、等时长、等条件、逐帧上报进度 | `MvxAwaitable`（`NextFrame` / `Delay` / `WaitUntil`） |
| 等待业务异步操作结果（导航、网络、YooAsset 完成事件、VM Initialize） | `Task` / `Task<T>` |
| 与 `WhenAll/WhenAny`/第三方 Task API 互操作 | `MvxAwaitable.AsTask()` |
| 框架代码中的“让一帧” | **禁止 `Task.Yield()`**，一律 `MvxAwaitable.NextFrame(ct)` |

按规则改造：

① **统一“等待操作完成并上报进度”辅助**，取代各文件里 `while(!op.IsDone) await Task.Yield()` 的拷贝：

```csharp
public static class MvxAsyncOp
{
    public static async Task AwaitAsync(
        AsyncOperationBase op,
        Action<float, string>? onProgress,
        CancellationToken ct)
    {
        while (!op.IsDone)
        {
            onProgress?.Invoke(op.Progress, op.OperationName);
            await MvxAwaitable.NextFrame(ct);   // 帧驱动 + 自动响应取消
        }
        ct.ThrowIfCancellationRequested();
    }
}
```

`MvxBootstrapUtil.AwaitOpAsync`、`YooAssetLoader.UnloadAllAsync`、`YooAssetSceneService` 统一使用它。

② **其余“让帧”点**：`MvxBootstrapRunner.RunAsync`、`MvxBootstrapHost.StartAsync/DisposeHostAsync` 等将 `await Task.Yield()` 换成 `await MvxAwaitable.NextFrame(ct)`。`MvxAwaitableDriver` 在 `Update` 驱动，节奏与 `Task.Yield` 接近，语义更明确。

③ **`ContinueOnCapturedContext` 收敛**：该标志只影响 MvvmCross 内部 `await`；框架等待全部走 `MvxAwaitable` 后即不受它影响。建议在注释中写明“仅作用于外部库内部 await”。

④ **线程约定**：框架内部禁止 `ConfigureAwait(false)` 后再触碰 Unity API；需要回到主线程时用 `MvxMainThreadDispatcher` 或 `ConfigureAwait(true)`。

**迁移成本**：低到中。改动集中在 6 个文件约 10 处循环，替换等待原语即可，风险小。完成后“框架所有等待都基于一个主线程帧调度器”才真正成立。

---

## 三、其他设计级观察（本轮未要求方案，记录待评估）

以下为设计层 review 中发现、尚未出具体方案的点，建议后续逐条评估：

6. **事件/消息与线程模型存在两套**：`MvxMessengerHub` 中 `SubscribeOnThreadPoolThread` 被 `[Obsolete(error:true)]` 禁用，但仍保留 `IMvxActionRunner` / `MvxThreadpoolActionRunner` 概念。建议明确“全平台单线程语义”，或给出平台条件化实现，不要留中间态。
7. **`MvxEngineLayerHost` 懒创建与预创建两种语义并存**：接口同时暴露 `Get`（懒创建）与 `EnsureAll`（预创建），`GetDefault()` 也会触发懒创建。建议统一为“构造期全量创建”或明确懒创建仅用于测试。
8. **`MvxEngineLayerDefinition` 承载 Canvas 技术细节**：带 `ResolutionWidth/Height`，但 `MvxUnityLayerHost` 优先复制父 CanvasScaler 配置。分辨率/缩放更应属于全局 View/Canvas 配置，而非每个层各自声明。
9. **生命周期与重入状态机偏手工**：`MvxBootstrapHost.StartAsync` 用 `while(true)` + `_disposed` 布尔 + `_bootstrapView ??=` 管理“引导-重试-热重启”，`MvxUnityHost.Dispose()` 还会 `ResetForTesting()` 重置全局 `Current`。建议抽显式状态机（Idle/Initializing/Running/Restarting/Failed）并由它驱动清理与通知。
10. **业务层 DI 扩展与框架职责边界略模糊**：示例 `GameEntry` 直接串 `AddXxxServices()`；`MvxTableProvider` 等内置插件需业务在 Infrastructure 里手工 `TryAddSingleton` 并传入工厂。建议框架提供 `AddBuiltInPlugins(...)` 之类的聚合扩展。

---

## 四、建议实施顺序

1. **第 5 点**（异步模型统一：改动最小、立刻消除模型分裂）
2. **第 3 点 ①**（绑定目标注入，顺带修 `MvxViewModelHelper` 静态缓存）
3. **第 4 点**（嵌套视图事务工厂，改 3 个调用点）
4. **第 1 点**（配置资产化，涉及编辑器与场景字段迁移，放最后）

---

## 五、附：本轮 review 覆盖范围说明

已通读的核心模块：Host/DI（`MvxUnityHost`、`MvxUnityHostBuilder`、`MvxUnityBindingValidator`）、Bootstrap 流水线与步骤、视图体系（`MvxEngineView`、`MvxEngineViewCreator`、`MvxEngineViewStack`、`MvxUnityVisualNode`、LayerHost）、Presenter（`MvxEngineViewPresenter`、`MvxUnityViewPresenter`、`MvxUnityWindowViewPresenter`）、绑定（`MvxViewBindingSet`、`MvxNestedViewBinding`、`MvxUnityBinding`、target binding）、异步（`MvxAwaitable` 系列）、平台、本地化、日志、部分插件与 EngineAssets（Audio、Font、YooAssets、TableProvider、Interactions、Messenger）。

尚未逐文件精读、建议下一轮覆盖：`BuildInPlugins` 其余子项（JsonLocalization/JsonConverter/Settings/UnityLocalization/ResourceLoader）、`Views/Components` 其余组件（`MvxButton`、`MvxSnapCarousel`、`MvxSafeAreaFitter`、`ScrollRectExtensions` 等）、`Editor/`（Builder 打包链路、Cloud 上传、字体子集、Variables Drawer）、`Assets/HotAssemblies` 示例工程。
