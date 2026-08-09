using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BioHandlerControl.Modle;

namespace BioHandlerControl
{
    public interface IBioHandlerRemoteControl
    {
        /// <summary>
        /// 获取连接状态
        /// </summary>
        /// <returns></returns>
        bool GetConnectStatus();
        /// <summary>
        /// 获取CTS名称
        /// </summary>
        /// <returns></returns>
        string GetCTSName();
        /// <summary>
        /// 连接
        /// </summary>
        Task<bool> ConnectAsync();

        /// <summary>
        /// 获取设备状态
        /// </summary>
        Status GetStatus();

        /// <summary>
        /// 获取变量集合
        /// </summary>
        List<Variable> GetVariables();

        /// <summary>
        /// 初始化
        /// </summary>
        bool Initialize();

        /// <summary>
        /// 加载程序
        /// </summary>
        bool LoadProtocol(string path);

        /// <summary>
        /// 设备暂停
        /// </summary>
        bool Pause();

        /// <summary>
        /// 设备继续
        /// </summary>
        bool Continue();

        /// <summary>
        /// 设备运行
        /// </summary>
        bool RunProtocol();

        /// <summary>
        /// 设置变量
        /// </summary>
        bool SetVariables(List<Variable> variables);

        /// <summary>
        /// 断开连接
        /// </summary>
        void Shutdown();

        /// <summary>
        /// 设备停止
        /// </summary>
        bool Stop();
    }
}
