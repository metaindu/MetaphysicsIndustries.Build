using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class TypeElement<T> : ZirconiaElement<T>, INameContainer
        where T : Build.Type//, new()
    {
        public TypeElement(T projectElement, InfoManager<T> infoManager)
            : base(projectElement, infoManager)
        {
            //inherited interfaces?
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
