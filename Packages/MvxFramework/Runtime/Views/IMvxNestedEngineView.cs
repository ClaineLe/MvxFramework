#nullable enable
namespace MvxCross.Views
{
    public interface IMvxNestedEngineView : IMvxEngineView
    {
        IMvxEngineView? ParentView { get; set; }
    }
}