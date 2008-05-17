using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StaticConstructorElement : ConstructorElementBase<StaticConstructor>
    {
        public StaticConstructorElement()
            : this(new StaticConstructor())
        {
        }

        public StaticConstructorElement(StaticConstructor projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Constructor"; }
        }
    }
}
