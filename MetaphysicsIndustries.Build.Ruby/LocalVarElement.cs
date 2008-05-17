using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class LocalVarElement : VariableElement
    {
        public LocalVarElement()
            : this(SystemType.GetSystemType(typeof(int)), "unnamedVariable")
        {
        }

        public LocalVarElement(Build.Type type, string name)
        {
            Variable = new LocalVar(type, name);
        }

        public LocalVar LocalVar
        {
            get { return (Variable as LocalVar); }
            set { Variable = value; }
        }

        public override Statement GenerateStatement(Dictionary<ConditionalElement,RubyElement> endPoints)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    base.InternalSerialize(ser);

        //    ser.WriteLine(LocalVar.GenerateDeclaration.ToString());
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, MetaphysicsIndustries.Collections.StringEnumerator lines)
        //{
        //    base.InternalDeserialize(des, lines);

        //    LocalVar.GenerateDeclaration = bool.Parse(lines.GetNext());
        //}
    }
}
