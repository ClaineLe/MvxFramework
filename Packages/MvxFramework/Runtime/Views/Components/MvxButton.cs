#nullable enable
using System;
using System.Collections;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Hosting;
using MvxFramework.Runtime.EngineAssets;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MvxFramework.Runtime.Views.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Mvx/Mvx Button")]
    public class MvxButton : Button
    {
        [Header("Cooldown")]
        [SerializeField, Tooltip("点击后多久才能再次触发；<=0 表示不冷却")]
        private float cooldownSeconds = 0.3f;

        [SerializeField, Tooltip("冷却计时是否忽略 timeScale（UI 一般勾选）")]
        private bool useUnscaledTime = true;

        [Header("Sound")]
        [SerializeField]
        private bool playSound = true;

        [SerializeField, Tooltip("交给 IMvxSoundService 的音效 id")]
        private string clickSoundId = "ui_click";

        [Header("Press Scale")]
        [SerializeField]
        private bool usePressScale = true;
        
        [SerializeField, Range(0.5f, 1f)]
        private float pressScale = 0.95f;
        
        [Header("Press Animation")]
        [SerializeField]
        private bool usePressAnimation = true;

        [SerializeField, Tooltip("按下、回弹各自的耗时（秒）")]
        private float pressDuration = 0.08f;

        [SerializeField]
        private AnimationCurve pressCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        /// <summary>点击被真正执行后触发（冷却中 / CanExecute 拒绝都不会触发）。</summary>
        public event Action<MvxButton>? Clicked;

        /// <summary>由视图绑定注入的命令，例如 <c>.For(v =&gt; v.Command).To(vm =&gt; vm.SelectCommand)</c>。</summary>
        public ICommand? Command { get; set; }

        private float _readyAtTime;

        /// <summary>是否处于冷却中。只做逻辑拦截，不改变 interactable。</summary>
        public bool IsCoolingDown => Now < _readyAtTime;

        /// <summary>剩余冷却秒数。</summary>
        public float CooldownRemaining => Mathf.Max(0f, _readyAtTime - Now);

        /// <summary>冷却进度（1 → 0），留给将来的遮罩/倒计时用，当前未消费。</summary>
        public float CooldownNormalized =>
            cooldownSeconds <= 0f ? 0f : Mathf.Clamp01(CooldownRemaining / cooldownSeconds);

        private float Now => useUnscaledTime ? Time.unscaledTime : Time.time;
        
        private Vector3 _baseScale;
        private Coroutine? _scaleRoutine;
        private bool _scaleDirty;

        private IMvxAudioService? _soundService;
        private bool _soundServiceResolved;

        protected override void Awake()
        {
            base.Awake();
            onClick.AddListener(HandleClick);
        }

        protected override void OnDestroy()
        {
            onClick.RemoveListener(HandleClick);
            base.OnDestroy();
        }

        // 按下 → 缩小
        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (!usePressScale) return;
            if (IsInteractable())
                AnimateScale(_baseScale * pressScale);
        }

        // 抬起 → 恢复
        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (!usePressScale) return;
            AnimateScale(_baseScale);
        }

        // 按住时拖出 → 恢复（仅仅悬停离开不处理）
        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (!usePressScale) return;
            if (IsPressed())
                AnimateScale(_baseScale);
        }

        private void AnimateScale(Vector3 target)
        {
            if (!usePressScale) return;

            StopScaleAnimation();                           // 打断上一次过渡，避免残留协程
            if (!usePressAnimation)
            {
                transform.localScale = target;              // 无过渡：直接到位
                return;
            }

            _scaleRoutine = StartCoroutine(ScaleRoutine(target));
        }

        private void StopScaleAnimation()
        {
            if (_scaleRoutine == null) return;
            StopCoroutine(_scaleRoutine);
            _scaleRoutine = null;
        }

        private IEnumerator ScaleRoutine(Vector3 target)
        {
            var from = transform.localScale;                       // 从当前值出发，快速点按不跳变
            var duration = Mathf.Max(0.0001f, pressDuration);

            for (var t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                var k = pressCurve.Evaluate(t / duration);
                transform.localScale = Vector3.Lerp(from, target, k);
                yield return null;
            }

            transform.localScale = target;
            _scaleRoutine = null;
        }
        
        protected override void OnEnable()
        {
            base.OnEnable();
            if (usePressScale)
                _baseScale = transform.localScale;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (!usePressScale) return;
            StopScaleAnimation();
            transform.localScale = _baseScale;
        }

        private void HandleClick()
        {
            // ① 冷却门控：冷却中直接吞掉，不置灰
            if (IsCoolingDown)
                return;

            // ② 命令自身拒绝（CanExecute = false）
            if (Command is { } command && !command.CanExecute(null))
                return;

            // ③ 先起算冷却，避免反馈/异步执行期间被连点
            if (cooldownSeconds > 0f)
                _readyAtTime = Now + cooldownSeconds;

            // ④ 反馈
            PlayClickSound();
            //PlayPressAnimation();
            Clicked?.Invoke(this);

            // ⑤ 执行
            Command?.Execute(null);
        }

        /// <summary>可重写以接入其它音效方案。</summary>
        protected virtual void PlayClickSound()
        {
            if (!playSound || string.IsNullOrEmpty(clickSoundId))
                return;

            if (!_soundServiceResolved)
            {
                _soundService = MvxHost.Current?.Services.GetService<IMvxAudioService>();
                _soundServiceResolved = _soundService != null;   // 只缓存成功结果，未注册时下次再试
            }

            _soundService?.PlaySfx(clickSoundId);
        }
    }
}
