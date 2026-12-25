#nullable enable
namespace MvxCross.Views
{
    /// <summary>
    /// 一次压栈的意图：由 presenter 把呈现 attribute 翻译成"引擎语义"，
    /// 使 <see cref="MvxEngineViewStack"/> 不必认识 Presenter 层的 attribute（分层单向）。
    /// </summary>
    internal readonly struct MvxEnginePushIntent
    {
        public MvxEnginePushIntent(string reuseKey, bool replacePrevious, bool overlay)
        {
            ReuseKey = reuseKey;
            ReplacePrevious = replacePrevious;
            Overlay = overlay;
        }

        /// <summary>复用身份键：压栈时<b>固定</b>，后续 PromoteToTop 不改写。</summary>
        public string ReuseKey { get; }

        /// <summary>为 true 时把原栈顶移出栈并销毁。</summary>
        public bool ReplacePrevious { get; }

        /// <summary>为 true 时保留下层可见。</summary>
        public bool Overlay { get; }
    }
}