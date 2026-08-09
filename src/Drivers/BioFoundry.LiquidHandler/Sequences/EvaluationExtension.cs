
using BioFoundry.ApplicationManager.Validates;

namespace BioFoundry.LiquidHandler.Sequences
{
    public static class EvaluationExtension
    {
        public static VariableEvaluation Clone(this VariableEvaluation evaluation) => new VariableEvaluation()
        {
            Left = evaluation.Left,
            Right = evaluation.Right,
            Evaluator = evaluation.Evaluator,
            LeftType = evaluation.LeftType,
            RightType = evaluation.RightType
        };
    }
}
