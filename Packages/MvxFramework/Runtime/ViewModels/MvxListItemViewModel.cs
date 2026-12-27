#nullable enable
using System.Threading.Tasks;
using MvvmCross.Commands;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.ViewModels
{
    public abstract class MvxListItemViewModel : MvxEngineViewModel, IMvxNestedEngineViewModel
    {
        public IMvxViewModel? ParentViewModel { get; set; }
        public abstract string? Identity { get; }

        private IMvxAsyncCommand? _clickCommand;
        public IMvxAsyncCommand ClickCommand => _clickCommand ??= new MvxAsyncCommand(OnClickCommand);

        protected virtual Task OnClickCommand()
            => ParentViewModel is IMvxListHost host ? host.SelectAsync(this) : Task.CompletedTask;
    }
    
    public abstract class MvxListItemViewModel<TParameter> : MvxListItemViewModel, IMvxViewModel<TParameter>
    {
        public abstract void Prepare(TParameter parameter);
    }
}