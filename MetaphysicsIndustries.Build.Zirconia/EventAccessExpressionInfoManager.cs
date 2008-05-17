
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventAccessExpressionInfoManager : ExpressionInfoManager<EventAccessExpression>
    {
        public EventAccessExpressionInfoManager()
            : base(new EventAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Event Access Expression"; }
        }
    }
}

