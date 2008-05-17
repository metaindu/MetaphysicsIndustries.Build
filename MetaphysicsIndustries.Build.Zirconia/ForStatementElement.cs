using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForStatementElement : LoopStatementElement<ForStatement>
    {
        public ForStatementElement()
            : this(new ForStatement())
        {
        }

        public ForStatementElement(ForStatement projectElement)
            : base(projectElement)
        {
            //Sections.Add(new StatementElementSection<ForStatement>());

        }

        public override string Header
        {
            get { return "For Statement"; }
        }
    }
}
