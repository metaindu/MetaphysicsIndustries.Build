using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ReturnStatementElement : StatementElementBase<ReturnStatement>
    {
        public ReturnStatementElement()
            : this(new ReturnStatement())
        {
        }

        public ReturnStatementElement(ReturnStatement projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Return Statement"; }
        }
    }
}
