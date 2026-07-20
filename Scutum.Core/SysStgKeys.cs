using System;

namespace Scutum.Core
{
    /// <summary>
    /// System Setting的实名参数类
    /// </summary>
    public class SysStgKeys
    {
        [SysStgAttibute(KeyType = "WOM", DefaultKeyValue = "True", Description = "自动审核完工报产单")]
        public bool AutoCheckProdCpltOrder;
    }

    public class SysStgAttibute : Attribute
    {
        public string KeyType;
        public string DefaultKeyValue;
        public string Description;
    }
}
