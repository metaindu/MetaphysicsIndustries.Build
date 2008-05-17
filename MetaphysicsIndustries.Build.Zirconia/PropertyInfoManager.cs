using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyInfoManager : InfoManager<Property>, INameContainer
    {
        public PropertyInfoManager()
            : base(new Property())
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        public override string Header
        {
            get { return "Property: " + ProjectElement.Name; }
        }
    }
}
