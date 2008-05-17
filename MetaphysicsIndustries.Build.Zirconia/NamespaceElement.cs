using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NamespaceElement : ZirconiaElement<Namespace>, INameContainer
    {
        public NamespaceElement()
            : this(new Namespace())
        {
        }

        public NamespaceElement(Namespace projectElement, InfoManager<Namespace> infoManager)
            : base(projectElement, infoManager)
        {
        }

        public override string Header
        {
            get { return "Namespace: " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
