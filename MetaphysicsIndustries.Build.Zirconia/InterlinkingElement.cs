using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class InterlinkingElement : ZirconiaElement<Interlinking>
    {
        public InterlinkingElement()
            : this(new Interlinking())
        {
        }

        public InterlinkingElement(Interlinking projectElement, InfoManager<Interlinking> infoManager)
            : base(projectElement, infoManager)
        {
        }

        public override string Header
        {
            get { return "Interlinking"; }
        }
    }
}
