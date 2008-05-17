using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class VariableInfoManager<T> : InfoManager<T>, INameContainer
        where T : Variable
    {
        public VariableInfoManager(T projectElement)
            : base(projectElement)
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        public override string Header
        {
            get { return ElementName + ": " + ProjectElement.Name; }
        }
    }
}
