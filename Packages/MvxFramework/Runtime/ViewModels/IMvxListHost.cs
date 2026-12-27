using System.Threading.Tasks;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.ViewModels
{
#nullable enable
    public interface IMvxListHost
    {
        Task SelectAsync(MvxListItemViewModel item);
    }
}