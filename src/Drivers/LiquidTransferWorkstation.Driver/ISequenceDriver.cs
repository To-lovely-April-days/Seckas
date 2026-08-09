using BioHandlerControl.Modle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidTransferWorkstation.Driver
{
    public interface ISequenceDriver
    {
        /// <summary>
        /// 移液工作站加载指定路径的程序
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        bool LoadProtocol(string protocolName, double timeoutInMin);

        /// <summary>
        /// 获取移液工作站CTS使用的变量集合
        /// </summary>
        /// <returns></returns>
        List<Variable> GetVariables();

        /// <summary>
        /// 更改移液工作站CTS使用的变量的值
        /// </summary>
        /// <param name="variables"></param>
        void SetVariables(List<Variable> variables);

        /// <summary>
        /// 初始化移液工作站
        /// </summary>
        void Initialize();


        /// <summary>
        /// 使停止状态下的移液工作站运行
        /// </summary>
        void RunProtocol(double timeoutInMin);

        /// <summary>
        /// 使运行状态下的移液工作站暂停
        /// </summary>
        void Pause();

        /// <summary>
        /// 使暂停状态下的移液工作站继续
        /// </summary>
        void Continue();

        /// <summary>
        /// 使运行状态下的移液工作站停止
        /// </summary>
        void Stop();
    }
}
