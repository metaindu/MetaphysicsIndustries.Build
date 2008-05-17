using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class MethodElementBase<T> : ZirconiaElement<T>, INameContainer
        where T : Method//, new()
    {
        public MethodElementBase(T projectElement, InfoManager<T> infoManager)
            : base(projectElement, infoManager)
        {
        }




        protected abstract string InternalHeader { get; }
        public override string Header
        {
            get { return InternalHeader + ": " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
