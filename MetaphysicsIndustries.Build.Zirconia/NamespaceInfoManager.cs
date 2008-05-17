using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NamespaceInfoManager : InfoManager<Namespace>, INameContainer
    {
        public NamespaceInfoManager()
            : base(new Namespace())
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        public override string Header
        {
            get { return "Namespace: " + ProjectElement.Name; }
        }
    }
}
