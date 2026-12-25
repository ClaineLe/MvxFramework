#nullable enable
using System;

namespace MvxCross.Presenters.Attributes
{
    public class MvxEngineChildPresentationAttribute : MvxEnginePresentationAttribute
    {
        public MvxEngineChildPresentationAttribute(Type hostViewType, string? slotKey = null)
        {
            HostViewType = hostViewType ?? throw new ArgumentNullException(nameof(hostViewType));
            SlotKey = slotKey ?? string.Empty;
        }

        public Type HostViewType { get; }
        public string SlotKey { get; }
    }
    
}