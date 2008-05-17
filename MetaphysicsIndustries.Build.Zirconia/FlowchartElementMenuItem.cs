using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class FlowchartElementMenuItem : ElementMenuItem<Statement, StatementList, StatementListInfoManager>
    {
        public FlowchartElementMenuItem(string text, IConnectionManager connectionManager)
            : base(text, connectionManager)
        {
        }

        protected override ZirconiaElement<StatementList> CreateElement()
        {
            return new FlowchartElement(new StatementListInfoManager());
        }
    }
}
