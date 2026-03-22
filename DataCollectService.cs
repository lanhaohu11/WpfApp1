using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    /// <summary>
    /// 上层数据采集服务（仅依赖IProtocolDriver，和协议无关）
    /// </summary>
    public class DataCollectService
    {
        private readonly DriverManager _driverManager;

        public DataCollectService(DriverManager driverManager)
        {
            _driverManager = driverManager;
        }

        /// <summary>
        /// 采集设备数据（上层只关心设备ID和采集项，不关心协议）
        /// </summary>
        public async Task<DeviceData> CollectDeviceDataAsync(int deviceId)
        {
            // 1. 获取驱动（屏蔽创建/协议差异）
            IProtocolDriver driver = _driverManager.GetDriver(deviceId);

            // 2. 连接设备（统一接口）
            if (driver.Status != DriverStatus.Connected)
            {
                await driver.ConnectAsync(CancellationToken.None);
            }

            // 3. 读取数据（统一接口，采集项和协议无关）
            var collectItems = new List<string> { "Temperature", "Pressure", "Flow" };
            DeviceData data = await driver.ReadDataAsync(collectItems, CancellationToken.None);
            data.DeviceId = deviceId;

            return data;
        }
    }
}
