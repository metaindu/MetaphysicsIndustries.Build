using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class EnumType : Type
    {
        public override Class BaseClass
        {
            get { return SystemTypes.EnumType; }
            set { }
        }

        public override bool IsSealed
        {
            get { return true; }
            set { }
        }
    }
}
