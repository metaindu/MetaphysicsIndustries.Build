using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DoWhileStatementElement : WhileStatementElementBase<DoWhileStatement>
    {
        public DoWhileStatementElement()
            : this(new DoWhileStatement())
        {
        }

        public DoWhileStatementElement(DoWhileStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Do While Statement"; }
        }
    }
}
