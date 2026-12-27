#nullable enable
using System;
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;

namespace MvxFramework.Runtime.ViewModels
{
    public sealed class MvxToastDialogViewModel : MvxDialogViewModelBase
    {
        public MvxToastDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

        private string _message = string.Empty;
        public string Message { get => _message; private set => SetProperty(ref _message, value); }

        private TimeSpan _duration = MvxInteractionDefaults.ToastDuration;
        public TimeSpan Duration { get => _duration; private set => SetProperty(ref _duration, value); }

        private MvxToastPosition? _position;
        public MvxToastPosition? Position { get => _position; private set => SetProperty(ref _position, value); }

        private float _backgroundAlpha;
        public float BackgroundAlpha { get => _backgroundAlpha; private set => SetProperty(ref _backgroundAlpha, value); }

        private string? _icon;
        public string? Icon { get => _icon; private set => SetProperty(ref _icon, value); }

        public void Prepare(MvxToastConfig config)
        {
            Message = config.Message;
            Duration = config.Duration ?? MvxInteractionDefaults.ToastDuration;
            Position = config.Position;
            BackgroundAlpha = config.BackgroundAlpha ?? MvxInteractionDefaults.ToastBackgroundAlpha;
            Icon = config.Icon;
        }

        public IMvxAsyncCommand DismissCommand => _dismiss ??= new MvxAsyncCommand(CloseAsync);
        private IMvxAsyncCommand? _dismiss;
    }
}