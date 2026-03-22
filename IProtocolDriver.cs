using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    /// <summary>
    /// 协议驱动统一接口（上层仅调用此接口，感知不到底层协议）
    /// </summary>
    public interface IProtocolDriver
    {
        /// <summary>
        /// 初始化连接参数（所有驱动都需要）
        /// </summary>
        void Init(Dictionary<string, object> connectionParams);

        /// <summary>
        /// 连接设备（屏蔽Modbus/S7/Socket的连接差异）
        /// </summary>
        Task<bool> ConnectAsync(CancellationToken cancellationToken);

        /// <summary>
        /// 读取设备数据（业务语义：读“采集项”，而非读“寄存器/DB块”）
        /// </summary>
        /// <param name="collectItems">采集项（如温度、压力，和协议无关）</param>
        Task<DeviceData> ReadDataAsync(List<string> collectItems, CancellationToken cancellationToken);

        /// <summary>
        /// 写入设备指令（业务语义：写“控制参数”，而非写“寄存器/DB块”）
        /// </summary>
        Task<bool> WriteCommandAsync(string commandKey, object value, CancellationToken cancellationToken);

        /// <summary>
        /// 断开连接
        /// </summary>
        void Disconnect();

        /// <summary>
        /// 驱动状态（上层统一判断）
        /// </summary>
        DriverStatus Status { get; }
    }

    /// <summary>
    /// 驱动状态（统一枚举）
    /// </summary>
    public enum DriverStatus
    {
        Disconnected,
        Connected,
        Error
    }

    /// <summary>
    /// 设备数据（统一返回格式，和协议无关）
    /// </summary>
    public class DeviceData
    {
        public int DeviceId { get; set; }
        public Dictionary<string, object> Data { get; set; } = new(); // 如{"Temperature":25.5, "Pressure":1.2}
        public DateTime CollectTime { get; set; }
        public bool IsSuccess { get; set; }
    }
}
