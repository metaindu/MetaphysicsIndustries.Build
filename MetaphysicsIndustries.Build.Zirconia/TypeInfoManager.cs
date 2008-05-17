using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class TypeInfoManager<T> : InfoManager<T>, INameContainer
        where T : Type
    {
        public TypeInfoManager(T projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return InternalHeader + ": " + ProjectElement.Name; }
        }

        protected abstract string InternalHeader { get; }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
