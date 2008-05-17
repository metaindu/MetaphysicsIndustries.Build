using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldInfoManager : InfoManager<Field>, INameContainer
    {
        public FieldInfoManager()
            : base(new Field())
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        public override string Header
        {
            get { return "Field: " + ProjectElement.Name; }
        }
    }
}
