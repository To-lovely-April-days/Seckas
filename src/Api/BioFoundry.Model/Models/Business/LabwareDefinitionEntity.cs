
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;
using System;
using System.ComponentModel;
using System.Xml.Linq; 

namespace BioFoundry.Model.Models
{
    [SugarTable("labwaredefinitions")]
    public class LabwareDefinitionEntity : RootEntityTkey<Guid>
    {
        [Description("耗材名称")]
        public string Name { get; private set; }

        [Description("物料号")]
        public string PartNumber { get; private set; }

        [Description("通道数")]
        public int Wells { get; private set; }

        [Description("高度 mm")]
        public double HeightInMm { get; private set; }

        [Description("堆叠高度 mm")]
        public double StackHeightInMm { get; private set; }

        [Description("夹紧偏移")]
        public double GripOffset { get; private set; }

        [Description("加盖高度")]
        public double LidHeight { get; private set; }

        [Description("是否有盖")]
        public bool IsLidded { get; private set; }

        [Description("密封圈厚度")]
        public double SealThickness { get; private set; }

        [Description("加盖夹紧偏移")]
        public double LidGripOffset { get; private set; }

        [Description("加盖堆叠高度")]
        public double LiddedStackHeight { get; private set; }

        [Description("加盖放置偏移")]
        public double LidPlacementOffset { get; private set; }
    }
}
