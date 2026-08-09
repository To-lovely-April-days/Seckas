
using System.Collections.Generic;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SequenceEvaluationRecord
    {
        public bool Used { get; set; }

        public List<SequenceStep> StepsToExecute { get; set; }

        public bool IsMove { get; set; }

        public Dictionary<int, bool> StepsShouldExecute { get; set; }

        public string StepsListString
        {
            get
            {
                string str = string.Empty;
                foreach (SequenceStep sequenceStep in this.StepsToExecute)
                    str = str + sequenceStep.SequenceNumber.ToString() + ", ";
                return str.Trim().TrimEnd(",".ToCharArray());
            }
        }

        public SequenceEvaluationRecord(
          bool isMove,
          Dictionary<int, bool> stepsShouldExecute,
          SequenceStep step)
        {
            this.IsMove = isMove;
            this.StepsToExecute = new List<SequenceStep>();
            this.StepsShouldExecute = stepsShouldExecute;
            this.StepsToExecute.Add(step);
        }

        public SequenceEvaluationRecord(
          bool isMove,
          Dictionary<int, bool> stepsShouldExecute,
          List<SequenceStep> steps)
        {
            this.IsMove = isMove;
            this.StepsToExecute = new List<SequenceStep>();
            this.StepsShouldExecute = stepsShouldExecute;
            foreach (SequenceStep step in steps)
                this.StepsToExecute.Add(step);
        }
    }
}
