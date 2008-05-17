using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MethodInfoManager : MethodInfoManagerBase<Method>, INameContainer
    {
        public MethodInfoManager()
            : base(new Method())
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        protected override string InternalHeader
        {
            get { return "Method"; }
        }
    }
}
