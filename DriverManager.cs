using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace WpfApp1
{
    /// <summary>
    /// 驱动管理器（统一管理所有设备驱动）
    /// </summary>
    public class DriverManager
    {
        private readonly IDriverFactory _driverFactory;
        private readonly IConfiguration _configuration;
        private readonly Dictionary<int, IProtocolDriver> _driverCache = new(); // 驱动缓存

        public DriverManager(IDriverFactory driverFactory, IConfiguration configuration)
        {
            _driverFactory = driverFactory;
            _configuration = configuration;
            // 启动时加载所有驱动
            LoadAllDrivers();
        }

        /// <summary>
        /// 加载配置文件，创建所有设备驱动
        /// </summary>
        private void LoadAllDrivers()
        {
            // 读取JSON配置
            var driverConfigs = _configuration.GetSection("DeviceDrivers").Get<List<DriverConfig>>();
            foreach (var config in driverConfigs)
            {
                IProtocolDriver driver = _driverFactory.CreateDriver(config);
                _driverCache.Add(config.DeviceId, driver);
            }
        }

        /// <summary>
        /// 上层业务获取驱动（屏蔽创建逻辑）
        /// </summary>
        public IProtocolDriver GetDriver(int deviceId)
        {
            if (_driverCache.TryGetValue(deviceId, out var driver))
            {
                return driver;
            }
            throw new KeyNotFoundException($"设备{deviceId}驱动未找到");
        }
    }

}
