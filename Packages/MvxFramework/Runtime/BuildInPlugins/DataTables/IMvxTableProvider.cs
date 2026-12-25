using System;
using System.Threading.Tasks;

namespace BuildInPlugins.DataTables
{
#nullable enable
    public interface IMvxTableProvider
    {
        Task LoadTables();
        
        Action<float, string>? ReportProgress { get; set; }
    }
}