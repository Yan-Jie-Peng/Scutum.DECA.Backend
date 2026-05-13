using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.IIoT
{
    public static class DataAcqArgs
    {
        public static AppSettingArgs AppSettings { get; set; } = new AppSettingArgs();
        public static ScutumContext DbContext { get; set; }
    }
}
