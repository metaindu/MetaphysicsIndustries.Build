using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class SwitchCase : ProjectElement
    {
        public override Project ParentProject
        {
            get { return null; }
        }

        public List<Expression> CaseLabels = new List<Expression>();

        public List<Statement> Statements = new List<Statement>();
    }

    public class SwitchStatement : Statement
    {
        public Expression Condition;
        public List<SwitchCase> Cases = new List<SwitchCase>();

        public readonly SwitchCase Default = new SwitchCase();
    }
}
