using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyElement : ZirconiaElement<Property>, INameContainer
    {
        public PropertyElement()
            : this(new Property())
        {
        }

        public PropertyElement(Property projectElement, InfoManager<Property> infoManager)
            : base(projectElement, infoManager)
        {
        }

        public override string Header
        {
            get { return "Property: " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
