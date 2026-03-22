using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    /// <summary>
    /// 驱动配置实体（映射JSON配置）
    /// </summary>
    public class DriverConfig
    {
        public int DeviceId { get; set; }
        public string ProtocolType { get; set; } = string.Empty;
        public string DriverClassName { get; set; } = string.Empty;
        public Dictionary<string, object> ConnectionParams { get; set; } = new();
    }
}
