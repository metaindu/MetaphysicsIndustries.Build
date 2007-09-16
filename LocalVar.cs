using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class LocalVar : Variable
    {
        public LocalVar()
        {
        }

        public LocalVar(Type type, string name) : base(type, name)
        {
        }

        public override Method ParentMethod
        {
            set
            {
                if (ParentMethod != value)
                {
                    if (ParentMethod != null)
                    {
                        ParentMethod.LocalVars.Remove(this);
                    }
                    base.ParentMethod = value;
                    if (ParentMethod != null)
                    {
                        ParentMethod.LocalVars.Add(this);
                    }
                }
            }
        }
    }
}
