using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StatementListElement : StatementContainerStatementElement<StatementList>
    {
        public StatementListElement()
            : this(new StatementList())
        {
        }

        public StatementListElement(StatementList projectElement)
            : base(projectElement)
        {
            //Sections.Add(new StatementElementSection<StatementList>());
        }

        public override string Header
        {
            get { return "Statement List"; }
        }
    }
}
