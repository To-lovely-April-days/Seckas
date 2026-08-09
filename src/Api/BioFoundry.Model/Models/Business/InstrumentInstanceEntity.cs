using System.ComponentModel;
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;

namespace BioFoundry.Model.Models
{
    /// <summary>
    /// 拖入台面中的实际仪器
    ///</summary>
    [SugarTable("instrumentinstances")]
    public class InstrumentInstanceEntity : RootEntityTkey<Guid>
    { 
        [Description("仪器名称")]
        public string InstanceName { get; private set; }
         
        [Description("序列号")]
        public string? SerialNumber { get; private set; }
         
        [Description("仪器IP 或 Com口")]
        public string RemoteIP { get; private set; }
         
        [Description("仪器端口")]
        public int RemotePort { get; private set; }
          
        [Description("指定的机器人 （暂时设定，后续可能多台机器人，通过算法动态指定）")]
        public string? DesignatedRobot { get; private set; }
             
        [Description("在台面中旋转的角度")]
        public double Rotation { get; private set; }
         
        [Description("离台面左边距离")]
        public double LayoutPositionLeftInMillimeters { get; private set; }
         
        [Description("离台面上边距离")]
        public double LayoutPositionTopInMillimeters { get; private set; }
          
         [Description("关闭延时时间 ms")]
        public int  ShutdownDelayms { get; private set; }
  
        [Description("是否选定为仿真模式")]
        public bool IsSelectivelySimulated { get; private set; }
         
        [Description("是否禁用")]
        public bool IsDisabled { get; private set; }
         
        [Description("是否锁定")]
        public bool IsLocked { get; private set; }
         
        [Description("是否远端模式")]
        public bool IsRemote { get; private set; }
         
        [Description("是否需要连接")]
        public bool ConnectOnDemand { get; private set; }
         
        [Description("是否需要设定延时关闭")]
        public bool DelayShutdown { get; private set; }
         
        [Description("是否已经连接")]
        public bool IsLinked { get; private set; }

        [Description("连接到的主机名称")]
        public string? LinkedTo { get; private set; }
         
        [Description("是否禁止Log")]
        public bool DisableTraceLogging { get; private set; }
         
        [Description("参数集合Id")]
        public Guid? ParameterStrategyId { get; private set; }
       
        [Description("仪器类型Id")]
        public Guid InstrumentId { get; private set; }

          
        [Description("仪器所在的台面Id")]
        public Guid LayoutId { get; private set; }

        [SugarColumn(IsIgnore = true)]
        public LayoutEntity Layout  { get; private set; }
         
    }
}
