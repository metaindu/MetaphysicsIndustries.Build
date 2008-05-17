using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public abstract class PropertyRepWrapperBase
    {
        public abstract object PropertyBase
        {
            get;
            set;
        }

        public abstract System.Type PropertyType
        {
            get;
        }

        public abstract object ParentObject
        {
            get;
        }
    }
}
