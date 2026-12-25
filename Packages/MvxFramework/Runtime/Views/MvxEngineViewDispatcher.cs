#nullable enable
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Presenters;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    public class MvxEngineViewDispatcher : MvxEngineThreadDispatcher, IMvxViewDispatcher
    {
        private readonly IMvxViewPresenter _presenter;
        private readonly ILogger? _logger;

        public MvxEngineViewDispatcher(ILoggerFactory loggerFactory, IMvxViewPresenter presenter)
        {
            _logger = loggerFactory.CreateLogger(GetType().Name);
            _presenter = presenter;
        }

        public async Task<bool> ShowViewModel(MvxViewModelRequest request)
        {
            await ExecuteOnMainThreadAsync(() =>
            {
                _logger?.LogTrace("Navigate requested to {ViewModelType}", request.ViewModelType);
                return _presenter.Show(request);
            }, maskExceptions:false);
            return true;
        }

        public async Task<bool> ChangePresentation(MvxPresentationHint hint)
        {
            await ExecuteOnMainThreadAsync(
                () => _presenter.ChangePresentation(hint),
                maskExceptions: false);
            return true;
        }
    }
}