#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Hosting;
using MvvmCross.Logging;
using MvvmCross.ViewModels;
using MvxCross.Views;

namespace MvxFramework.Runtime.Hosting
{
    internal sealed class MvxUnityHost : MvxHost, IDisposable
    {
        private readonly IDisposable? _provider;

        internal MvxUnityHost(IServiceProvider services) : base(services)
        {
            _provider = services as IDisposable; 
        }

        public override async Task Start()
        {
            SetAsCurrent();

            // ══════ 阶段 ③：装配 ══════
            Assemble();

            // ══════ 阶段 ④：导航 ══════
            var appStart = Services.GetService<IMvxAppStart>();
            if (appStart is not null && !appStart.IsStarted)
                await appStart.StartAsync();
        }

        /// <summary>
        /// 装配阶段：把 AppEntry 的静态声明变成运行时结构。
        /// 一定在导航之前完成 —— 所以首次 Navigate 拿到的视图和层都是就绪的。
        /// </summary>
        private void Assemble()
        {
            var log = MvxLogHost.GetLog<MvxUnityHost>();

            // 1) 视图容器：只构造（不再有"解析即扫描"的隐式副作用）
            var views = Services.GetRequiredService<IMvxEngineViewCreator>();
            log?.LogInformation("装配：视图容器就绪（{Container}）", views.GetType().Name);

            // 2) 视图映射：显式执行所有延迟注册（程序集扫描 / 显式登记）。
            //    时机固定在这里，与"谁先解析 IMvxViewsContainer"完全解耦；
            //    MvxViewsContainer.Add 是覆盖写，重复装配也安全。
            var registrations = Services.GetServices<IMvxEngineViewRegistration>().ToArray();
            var typeFinder = Services.GetService<IMvxViewModelTypeFinder>();
            foreach (var registration in registrations)
                registration.Apply(views, typeFinder);

            log?.LogInformation("装配：视图映射注册 {Count} 项", registrations.Length);

            // 3) UI 层宿主：构造即完成不变量校验（层名 / 排序值 / 默认层唯一）
            var layerHost = Services.GetRequiredService<IMvxEngineLayerHost>();
            log?.LogInformation("装配：UI 层 {Count} 个 [{Layers}]",
                layerHost.Layers.Count,
                string.Join(", ", layerHost.Layers.Select(l => $"{l.Name}={l.SortingOrder}")));

            // 4) 预创建层节点
            layerHost.EnsureAll();
        }

        public void Dispose()
        {
            if (ReferenceEquals(Current, this))
                ResetForTesting();
            _provider?.Dispose();
        }
    }
}