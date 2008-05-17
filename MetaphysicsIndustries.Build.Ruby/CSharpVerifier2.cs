using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class CSharpVerifier2 : CSharpVerifier
    {
        public override void VerifyStatement(Statement statement, VerificationReport report)
        {
            if (statement is RubyElement.ActionStatement)
            {
            }
            else
            {
                base.VerifyStatement(statement, report);
            }
        }

        public override void VerifyExpression(Expression expr, VerificationReport report)
        {
            if (expr is RubyElement.TextExpression)
            {
            }
            else
            {
                base.VerifyExpression(expr, report);
            }
        }
    }
}
