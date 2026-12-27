#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MvvmCross.Navigation;
using MvxCross.Presenters.Hints;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.ViewModels
{
    /// <summary>
    /// 页签宿主 ViewModel 基类。
    /// <para>选中态只由「用户点击」和「首次出现的默认页」决定，不对前台页做反向推断。</para>
    /// </summary>
    public abstract class MvxTabHostViewModel<TItemViewModel, TParameter>
        : MvxEngineViewModel, IMvxListHost
        where TItemViewModel : MvxTabItemViewModel<TParameter>
        where TParameter : notnull
    {
        private readonly IMvxNavigationService _navigationService;
        private readonly List<TItemViewModel> _tabs = new();

        private TItemViewModel? _defaultTab;
        private string? _selectedIdentity;
        private bool _defaultApplied;

        protected MvxTabHostViewModel(IMvxNavigationService navigationService)
            => _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

        /// <summary>页签列表（构建完成后只读）。</summary>
        public IReadOnlyList<TItemViewModel> TabViewModels => _tabs;

        protected async Task Register(TParameter parameter, bool isDefault = false)
        {
            var item = await this.CreateNestedViewModel<TItemViewModel, TParameter>(parameter);

            // Identity 由业务实现，框架只做契约校验：非空 + 唯一（它同时被用作列表节点名）
            if (string.IsNullOrEmpty(item.Identity))
                throw new InvalidOperationException(
                    $"{typeof(TItemViewModel).Name}.Identity 为空：页签 Identity 必须非空且唯一");

            foreach (var exists in _tabs)
            {
                if (string.Equals(exists.Identity, item.Identity, StringComparison.Ordinal))
                    throw new InvalidOperationException(
                        $"页签 Identity 重复：{item.Identity}（{typeof(TItemViewModel).Name}）");
            }

            _tabs.Add(item);
            if (_defaultTab == null && isDefault)
                _defaultTab = item;
        }

        public override void ViewAppeared()
        {
            base.ViewAppeared();

            // 只在首次出现、且尚无选中项时自动进默认页；之后每次 appear 都不再干预
            if (_defaultApplied || _selectedIdentity != null || _defaultTab is not { } tab)
                return;

            _defaultApplied = true;
            _ = SelectAsync(tab);
        }

        /// <summary>点击页签：先点亮（同步），再按需跳页（异步）。两件事互不依赖。</summary>
        public virtual async Task SelectAsync(MvxListItemViewModel item)
        {
            if (item is not TItemViewModel tab)
                return;

            SetSelected(tab);                    // 点亮：读 item.Identity，不需要外部 id

            if (tab.JumpToViewModelType is { } target)
                await _navigationService.ChangePresentation(new MvxEnginePagePresentationHint(target));
        }

        /// <summary>按 Identity 点亮，其余全灭。传 null 表示全部熄灭。</summary>
        protected void SetSelected(MvxListItemViewModel? item)
        {
            var identity = item?.Identity;
            _selectedIdentity = string.IsNullOrEmpty(identity) ? null : identity;

            foreach (var vm in TabViewModels)
            {
                vm.IsSelected = _selectedIdentity != null
                                && string.Equals(vm.Identity, _selectedIdentity, StringComparison.Ordinal);
            }
        }
    }
}
