using System.Threading.Tasks;

namespace MvxCross.ViewModels
{
#nullable enable
    public interface IMvxListHost
    {
        Task SelectAsync(MvxListItemViewModel item);
    }
}