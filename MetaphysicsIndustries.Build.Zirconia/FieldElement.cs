using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldElement : ZirconiaElement<Field>, INameContainer
    {
        public FieldElement()
            : this(new Field())
        {
        }

        public FieldElement(Field projectElement, InfoManager<Field> infoManager)
            : base(projectElement, infoManager)
        {
        }

        public override string Header
        {
            get { return "Field: " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
