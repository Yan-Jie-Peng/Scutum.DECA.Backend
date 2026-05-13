using System;

namespace Scutum.Core
{
    /// <summary>
    /// System Setting的实名参数类
    /// </summary>
    public class SystemSettingArgs
    {
        [SystemSettingAttibute(KeyType = "SYS", DefaultKeyValue = "True", Description = "启用模具管理功能")]
        public bool EnableMoldManagement;

        [SystemSettingAttibute(KeyType = "SYS", DefaultKeyValue = "False", Description = "启用工艺管理功能")]
        public bool EnableProcessManagement;

        [SystemSettingAttibute(KeyType = "WOM", DefaultKeyValue = "True", Description = "自动审核完工报产单")]
        public bool AutoCheckPCO;

        [SystemSettingAttibute(KeyType = "EQP", DefaultKeyValue = "False", Description = "自动审核设备维修申请单")]
        public bool AutoCheckERRO;

        [SystemSettingAttibute(KeyType = "EQP", DefaultKeyValue = "False", Description = "自动审核设备维修单")]
        public bool AutoCheckERO;

        [SystemSettingAttibute(KeyType = "MLD", DefaultKeyValue = "False", Description = "自动审核模具维修申请单")]
        public bool AutoCheckMRRO;

        [SystemSettingAttibute(KeyType = "MLD", DefaultKeyValue = "False", Description = "自动审核模具维修单")]
        public bool AutoCheckMRO;
    }

    public class SystemSettingAttibute : Attribute
    {
        public string KeyType;
        public string DefaultKeyValue;
        public string Description;
    }
}
