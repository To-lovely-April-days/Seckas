using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioHandlerControl.Modle
{
    public struct Event
    {
        /// <summary>
        /// 事件ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 事件类型
        /// </summary>
        public EventType Type { get; set; }
        /// <summary>
        /// 事件内容
        /// </summary>
        public string Message { get; set; }
    }
    public enum EventType
    {
        Alarms,
        Warnings,
        Statuses
    }
}
