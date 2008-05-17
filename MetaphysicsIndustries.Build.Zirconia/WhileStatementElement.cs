using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class WhileStatementElement : WhileStatementElementBase<WhileStatement>
    {
        public WhileStatementElement()
            : this(new WhileStatement())
        {
        }

        public WhileStatementElement(WhileStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "While Statement"; }
        }
    }
}
