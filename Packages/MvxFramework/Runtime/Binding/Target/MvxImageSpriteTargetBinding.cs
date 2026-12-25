#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using MvvmCross.Hosting;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding.Target
{
    /// <summary>
    /// string(图标名) → Image.sprite / MvxImage.SpriteName。
    /// · 普通 Image ：本 binding 负责异步加载的完整生命周期（取消 / 销毁丢弃 / 引用计数释放）。
    /// · MvxImage    ：委托给组件（组件自己负责异步加载 + 多语言重载），本 binding 不持有任何引用。
    /// </summary>
    public sealed class MvxImageSpriteTargetBinding : MvxTargetBinding
    {
        private readonly Image _image;
        private readonly MvxImage? _mvxImage;   // 目标就是 MvxImage 时，加载/语言/释放全归组件

        // 以下三项仅“普通 Image”路径使用
        private IMvxSpriteLoader? _sprites;                                    // 懒解析
        private readonly CancellationTokenSource _cts = new();
        private string? _currentKey;

        public MvxImageSpriteTargetBinding(Image image) : base(image)
        {
            _image    = image ?? throw new ArgumentNullException(nameof(image));
            _mvxImage = image as MvxImage;
        }

        public override Type TargetValueType => typeof(string);
        public override MvxBindingMode DefaultMode => MvxBindingMode.OneWay;

        public override void SetValue(object? value)
        {
            var key = value as string;

            // ── ① MvxImage：只把 key 交给组件（空/空白 → 交给组件清空）──
            if (_mvxImage != null)
            {
                _mvxImage.SpriteName = string.IsNullOrWhiteSpace(key) ? string.Empty : key!;
                return;
            }

            // ── ② 普通 Image：原有逻辑 ──
            if (_image == null)
                return;

            if (string.IsNullOrWhiteSpace(key))
            {
                Apply(null, null);
                return;
            }

            if (string.Equals(_currentKey, key, StringComparison.Ordinal))
                return;

            _ = LoadAsync(key!, _cts.Token);
        }

        private async Task LoadAsync(string key, CancellationToken ct)
        {
            Sprite? sprite = null;
            try
            {
                sprite = await Sprites.LoadAsync(key, ct);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception)
            {
                sprite = null;
            }

            if (ct.IsCancellationRequested || _image == null)
            {
                if (sprite != null)
                    Sprites.Release(key);   // 只还真实取得的引用
                return;
            }

            Apply(sprite, key);
        }

        private void Apply(Sprite? sprite, string? key)
        {
            if (_image != null)
                _image.sprite = sprite;

            if (string.Equals(_currentKey, key, StringComparison.Ordinal))
                return;                     // 同 key：引用已由 loader 交接，不重复 Release

            if (_currentKey != null)
                _sprites!.Release(_currentKey);

            _currentKey = key;
        }

        protected override void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                try { _cts.Cancel(); } catch { /* ignore */ }
                _cts.Dispose();

                // ★ MvxImage 路径：引用归组件管，这里绝不能碰 `_sprites`（它是 null）。
                if (_mvxImage == null && _currentKey != null)
                {
                    _sprites!.Release(_currentKey);
                    _currentKey = null;
                }
            }

            base.Dispose(isDisposing);
        }

        /// <summary>懒解析：MvxImage 路径根本用不到，避免无谓依赖 MvxHost。</summary>
        private IMvxSpriteLoader Sprites
            => _sprites ??= MvxHost.Current?.Services.GetRequiredService<IMvxSpriteLoader>()
                            ?? throw new InvalidOperationException("IMvxSpriteLoader 未注册或宿主未就绪。");
    }
}
