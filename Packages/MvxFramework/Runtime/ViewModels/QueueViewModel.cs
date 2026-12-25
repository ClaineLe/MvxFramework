#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.Asynchronous;

namespace MvxFramework.Runtime.ViewModels
{
    /// <summary>
    /// 队列弹窗：逐条导航呈现 + 全部播完后自关。条目类型异构，所以持接口列表。
    /// </summary>
    public class QueueViewModel : MvxViewModel
    {
        private readonly IMvxNavigationService _navigation;
        private readonly ILogger? _log = MvxLogHost.GetLog<QueueViewModel>();
        private readonly List<IMvxQueueItemViewModel> _items = new();
        private readonly TaskCompletionSource<bool> _completion =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly CancellationTokenSource _cts = new();

        private int _currentIndex = -1;
        private bool _started;
        private bool _closed;
        private bool _finished;

        public QueueViewModel(IMvxNavigationService navigation)
            : this(navigation, null) { }

        public QueueViewModel(
            IMvxNavigationService navigation,
            IEnumerable<IMvxQueueItemViewModel>? items)
        {
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            if (items != null)
                _items.AddRange(items);
        }

        public IReadOnlyList<IMvxQueueItemViewModel> Items => _items;

        public int Count => _items.Count;

        public int CurrentIndex
        {
            get => _currentIndex;
            private set => SetProperty(ref _currentIndex, value);
        }

        /// <summary>播完并自关为 true；被外部关掉为 false。</summary>
        public Task<bool> Completion => _completion.Task;

        /// <summary>导航前先把条目加完（也可直接走构造参数）。</summary>
        public void Add(IMvxQueueItemViewModel item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _items.Add(item);
            RaisePropertyChanged(nameof(Count));
        }

        public override void ViewAppeared()
        {
            base.ViewAppeared();

            if (_started) return;
            _started = true;

            _ = PlayAsync();
        }

        private async Task PlayAsync()
        {
            try
            {
                for (var i = 0; i < _items.Count; i++)
                {
                    _cts.Token.ThrowIfCancellationRequested();

                    CurrentIndex = i;
                    var item = _items[i];

                    // 走导航把条目视图推进宿主槽，presenter 负责建视图 + 压栈
                    if (!await _navigation.Navigate(item))
                    {
                        _log?.LogWarning("队列条目 {Item} 呈现失败，已跳过。", item.GetType().Name);
                        continue;
                    }

                    item.SetCurrent(true);
                    await item.Completion.WithCancellationAsync(_cts.Token);
                    item.SetCurrent(false);

                    await _navigation.Close(item);   // 播完移出槽，给下一条腾位置
                }

                _finished = true;
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                _log?.LogError(ex, "队列播放异常，已中断。");
            }
            finally
            {
                _completion.TrySetResult(_finished);   // 播完 true，被打断 false

                if (_finished)
                    await CloseSafeAsync();
            }
        }

        private async Task CloseSafeAsync()
        {
            if (_closed) return;
            _closed = true;

            try
            {
                await _navigation.Close(this);
            }
            catch (Exception ex)
            {
                _log?.LogError(ex, "队列弹窗关闭失败。");
            }
        }

        public override void ViewDestroy(bool viewFinishing = true)
        {
            if (!_finished)   // 被打断：复位条目、交付 false、取消等待
            {
                for (var i = 0; i < _items.Count; i++)
                    _items[i].SetCurrent(false);

                _completion.TrySetResult(false);

                try { _cts.Cancel(); } catch (ObjectDisposedException) { }
            }

            base.ViewDestroy(viewFinishing);
        }
    }
}
