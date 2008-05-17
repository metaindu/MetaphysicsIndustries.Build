using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class FlowchartStatementSectionItemAdder : ItemAdder<Statement, StatementList, FlowchartElement>
    {
        public FlowchartStatementSectionItemAdder(ICollectionValueManager<Statement> valueManager)
            : base(valueManager)
        {
        }
        
        public override string Name
        {
            get { return "Flowchart"; }
        }
    }
}
