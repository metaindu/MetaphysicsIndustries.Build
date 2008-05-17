using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class CSharpRenderer2 : CSharpRenderer
    {
        public override void RenderStatement(Method method, Statement statement, StringBuilder sb, string indent)
        {
            if (statement is RubyElement.ActionStatement)
            {
                RubyElement.ActionStatement stmt = (statement as RubyElement.ActionStatement);

                string codeText = stmt.Action ?? string.Empty;

                if (!string.IsNullOrEmpty(stmt.Description))
                {
                    sb.Append(indent);
                    sb.Append("//");
                    sb.Append(stmt.Description);
                    sb.AppendLine();
                    sb.AppendLine();
                }

                string[] sep = { "\n", "\r" };
                string[] lines = codeText.Split(sep, StringSplitOptions.RemoveEmptyEntries);

                foreach (string line in lines)
                {
                    sb.Append(indent);
                    sb.Append(line);
                    sb.AppendLine();
                }

                sb.AppendLine();
            }
            else
            {
                base.RenderStatement(method, statement, sb, indent);
            }
        }

        public override void RenderExpression(Expression expression, StringBuilder sb)
        {
            if (expression is RubyElement.TextExpression)
            {
                sb.Append((expression as RubyElement.TextExpression).Text);
            }
            else
            {
                base.RenderExpression(expression, sb);
            }
        }

        protected override int GetExpressionPrecedence(Expression expression)
        {
            if (expression is RubyElement.TextExpression)
            {
                return 0;
            }
            else
            {
                return base.GetExpressionPrecedence(expression);
            }
        }
    }
}
