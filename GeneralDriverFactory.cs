using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    public class GeneralDriverFactory : IDriverFactory
    {
        private readonly ILogger _logger;

        public GeneralDriverFactory(ILogger logger)
        {
            _logger = logger;
        }

        public IProtocolDriver CreateDriver(DriverConfig config)
        {
            try
            {
                // 1. 通过反射加载驱动类（全限定名来自配置文件）
                Type driverType = Type.GetType(config.DriverClassName);
                if (driverType == null)
                {
                    throw new ArgumentException($"驱动类{config.DriverClassName}未找到");
                }

                // 2. 创建驱动实例（无参构造/带参数构造）
                object driverInstance = Activator.CreateInstance(driverType);

                // 3. 初始化驱动连接参数（统一接口方法）
                IProtocolDriver driver = (IProtocolDriver)driverInstance;
                driver.Init(config.ConnectionParams);

                _logger.Info($"设备{config.DeviceId}驱动{config.ProtocolType}创建成功");
                return driver;
            }
            catch (Exception ex)
            {
                _logger.Error($"设备{config.DeviceId}驱动创建失败：{ex.Message}");
                throw; // 向上抛，触发上层异常处理/补偿
            }
        }
    }
}
