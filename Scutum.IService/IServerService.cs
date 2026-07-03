using System.Collections.Generic;
using System.Threading.Tasks;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IServerService
    {
        Task<NetworkInfoDto> GetNetWorkInfo();

        Task SetNetWorkInfo(NetworkInfoDto networkInfo);

        /// <summary>
        /// 获取数据库备份策略
        /// </summary>
        Task<DatabaseStorageStrategyDto> GetDatabaseStorageStrategy();

        /// <summary>
        /// 保存数据库备份策略
        /// </summary>
        Task SetDatabaseStorageStrategy(DatabaseStorageStrategyDto strategy);

        /// <summary>
        /// 定时任务调用：按策略间隔判断是否执行备份
        /// </summary>
        Task ExecuteScheduledDatabaseBackup();

        /// <summary>
        /// 立即执行数据库备份
        /// </summary>
        Task<string> BackupDatabaseNow();

        /// <summary>
        /// 获取备份文件列表
        /// </summary>
        Task<List<DatabaseBackupFileDto>> GetDatabaseBackupFiles();
    }
}
