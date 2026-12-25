#nullable enable
using System;

namespace MvxCross.ViewModels
{
    public interface IMvxTabItemViewModel
    {
        public bool IsSelected { get; set; }
    }

    /// <summary>
    /// 页签项 VM 基类。
    /// <para>Identity 由具体实现按业务给出（必须非空、唯一、稳定），框架只消费不赋值。</para>
    /// </summary>
    public abstract class MvxTabItemViewModel<TParameter> : MvxListItemViewModel<TParameter>, IMvxTabItemViewModel
    {
        protected TParameter? Parameter { get; private set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        /// <summary>点击该页签要跳转的页面；null 表示只切换选中、不换页。</summary>
        public virtual Type? JumpToViewModelType => null;

        public override void Prepare(TParameter parameter) => Parameter = parameter;
    }
}