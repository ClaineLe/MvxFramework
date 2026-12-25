#nullable enable
using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Base;
using MvvmCross.Exceptions;
using MvvmCross.Presenters;
using MvvmCross.Views;
using MvxCross.Presenters;
using MvxCross.Views;

namespace MvxFramework.Runtime.Hosting
{
    internal static class MvxUnityBindingValidator
    {
        /// <summary>
        /// 只校验"注册描述"，不解析实例。
        /// <para>用 <c>GetService&lt;T&gt;()</c> 取实例做校验，会把构造副作用提前到校验阶段：
        /// <see cref="MvxEngineThreadDispatcher"/> 的主线程断言、视图容器工厂里的程序集扫描都会在这里发生，
        /// 报错形似"绑定层不完整"，却与真正的原因无关。</para>
        /// </summary>
        public static void Validate(IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            Require<IMvxEngineViewPresenter>(services);       // 引擎 Presenter（真实注册点）
            Require<IMvxViewPresenter>(services);             // Presenter 别名（转发到前者）
            Require<IMvxViewsContainer>(services);            // 视图容器
            Require<IMvxViewDispatcher>(services);            // 视图调度
            Require<IMvxMainThreadAsyncDispatcher>(services); // 主线程调度
            Require<IMvxEngineViewCreator>(services);         // 视图创建
            Require<IMvxResourceLoader>(services);            // 资源加载 ★
            Require<IMvxEngineLayerHost>(services);           // UI 层集合（不变量校验已移到 Assemble）
            Require<IMvxMainThreadDispatcher>(services);
            Require<IMvxUnitySettings>(services);
        }

        private static void Require<T>(IServiceCollection services)
        {
            if (services.All(d => d.ServiceType != typeof(T)))
                throw new MvxException($"绑定层不完整：未注册 {typeof(T).Name}。请检查 IMvxEngineBinding 实现。");
        }
    }
}