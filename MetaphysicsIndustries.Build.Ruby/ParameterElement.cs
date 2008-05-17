using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class ParameterElement : VariableElement
    {
        public ParameterElement()
            : this(SystemType.GetSystemType(typeof(int)), "unnamedParameter")
        {
        }

        public ParameterElement(Build.Type type, string name)
        {
            Variable = new Parameter(type, name);
        }

        public Parameter Parameter
        {
            get { return (Variable as Parameter); }
            set { Variable = value; }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            throw new Exception("The method or operation is not implemented.");
        }

    }
}
