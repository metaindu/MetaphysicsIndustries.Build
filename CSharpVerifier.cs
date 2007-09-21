using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class CSharpVerifier : Verifier
    {
        public override void VerifyName(string name, object parentObject, VerificationReport report)
        {
            if (name.Length > 0)
            {
                if (char.IsNumber(name[0]))
                {
                    report.Add(new VerificationReportEntry("Invalid characters in name", parentObject));
                }
            }
            else if (!(parentObject is Namespace && (parentObject as Namespace).ParentNamespace == null ))
            {
                report.Add(new VerificationReportEntry("The name is empty", parentObject));
            }

            if (!(parentObject is Destructor))
            {
                foreach (char ch in name)
                {
                    if (!(char.IsLetterOrDigit(ch) || ch == '_'))
                    {
                        report.Add(new VerificationReportEntry("Invalid characters in name", parentObject));
                    }
                }
            }
        }

        public Type GetExpressionType(Expression expression)
        {

            if (expression == null)
            {
                return null;
            }

            if (expression is NullExpression)
            {
                return SystemType.GetSystemType(typeof(void));
            }

            if (expression is ThisExpression)
            {
                Statement parentStatement = expression.ParentStatement;
                Method parentMethod = parentStatement.ParentMethod;
                Type parentType = parentMethod.ParentType;
                return parentType;
            }

            if (expression is BooleanLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(bool));
            }

            if (expression is StringLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(string));
            }

            if (expression is CharLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(char));
            }

            if (expression is IntegerLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(long));
            }

            if (expression is SingleLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(Single));
            }

            if (expression is DoubleLiteralExpression)
            {
                return SystemType.GetSystemType(typeof(Double));
            }

            if (expression is EqualExpression ||
                expression is NotEqualExpression ||
                expression is GreaterOrEqualExpression ||
                expression is GreaterThanExpression ||
                expression is LessOrEqualExpression ||
                expression is LessThanExpression)
            {
                return SystemType.GetSystemType(typeof(bool));
            }

            //if (expression is para

            if (expression is ArrayElementAccessExpression)
            {
                return GetExpressionType((expression as ArrayElementAccessExpression).Value);
            }

            if (expression is UnaryOperationExpression)
            {
                return GetExpressionType((expression as UnaryOperationExpression).Operand);
            }

            if (expression is BinaryOperationExpression)
            {
                BinaryOperationExpression boe = expression as BinaryOperationExpression;

                if (boe.LeftOperand != null)
                {
                    return GetExpressionType(boe.LeftOperand);
                }
                else if (boe.RightOperand != null)
                {
                    return GetExpressionType(boe.RightOperand);
                }
                else
                {
                    return null;
                }
            }

            if (expression is MethodCallExpression)
            {
                MethodCallExpression mce = (expression as MethodCallExpression);

                if (mce.MemberMethod != null && mce.MemberMethod.ReturnType != null)
                {
                    return mce.MemberMethod.ReturnType;
                }
                
                return SystemType.GetSystemType(typeof(void));
            }

            if (expression is PropertyAccessExpression)
            {
                PropertyAccessExpression pae = expression as PropertyAccessExpression;

                if (pae.MemberProperty != null && pae.MemberProperty.PropertyType != null)
                {
                    return pae.MemberProperty.PropertyType;
                }

                return SystemType.GetSystemType(typeof(void));
            }

            if (expression is ParameterAccessExpression)
            {
                ParameterAccessExpression pae = expression as ParameterAccessExpression;

                if (pae.Param != null && pae.Param.Type != null)
                {
                    return pae.Param.Type;
                }

                return SystemType.GetSystemType(typeof(void));
            }

            if (expression is LocalVarAccessExpression)
            {
                LocalVarAccessExpression lvae = expression as LocalVarAccessExpression;

                if (lvae.Variable != null && lvae.Variable.Type != null)
                {
                    return lvae.Variable.Type;
                }

                return SystemType.GetSystemType(typeof(void));
            }

            return SystemType.GetSystemType(typeof(object));
            //throw new InvalidOperationException("Unknown kind of expression: " + expression.ToString());
        }
    }
}
