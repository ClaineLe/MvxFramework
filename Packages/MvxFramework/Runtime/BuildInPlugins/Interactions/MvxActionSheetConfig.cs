#nullable enable
using System.Collections.Generic;

namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxActionSheetConfig
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public MvxActionSheetOption? Destructive { get; set; }
        public IList<MvxActionSheetOption> Options { get; } = new List<MvxActionSheetOption>();
        
        /// <summary>
        /// 点面板外的空白（遮罩）是否等同于点「取消」。默认 false = 保持原有行为。
        /// 注意：这条路径的结果来自 ViewDestroy，只保证 IsCancel = true、Index = -1，
        /// Id / Text 均为 null，不要用 Id 判断取消。
        /// </summary>
        public bool CancelOnMaskClick { get; set; }
    }
}