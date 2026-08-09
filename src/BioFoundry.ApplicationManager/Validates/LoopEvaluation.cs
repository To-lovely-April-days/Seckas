using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Validates
{
    [Serializable]
    public class LoopEvaluation : VariableEvaluation, IViewable
    {

        private LoopEvaluationType _EvaluationType;
        [XmlAttribute]
        public LoopEvaluationType EvaluationType
        {
            get
            {
                return _EvaluationType;
            }
            set
            {
                SetProperty(ref _EvaluationType, value);
            }
        }


        private int _FileLineIndex;
        [XmlIgnore]
        public int FileLineIndex
        {
            get
            {
                return _FileLineIndex;
            }
            set
            {
                SetProperty(ref _FileLineIndex,value);
            }
        }
         
        private bool _SkipFirstLine = true;
        [XmlAttribute]
        public bool SkipFirstLine
        {
            get
            {
                return _SkipFirstLine;
            }
            set
            {
              SetProperty(ref _SkipFirstLine,value); 
            }
        }


        private ObservableCollection<string> _StringVariables;
        [XmlArray]
        public ObservableCollection<string> StringVariables
        {
            get
            {
                return _StringVariables;
            }
            set
            {
                SetProperty(ref _StringVariables, value);
            }
        }

        public override bool Evaluate(Parameters parameters)
        {
            if (EvaluationType == LoopEvaluationType.Variable)
            {
                return base.Evaluate(parameters);
            }
            return true;
        }

        public void Initialize()
        {
            FileLineIndex = 0;
        }

        public object GetView(ViewContext context)
        {
            throw new NotImplementedException();
        }
    }
}
