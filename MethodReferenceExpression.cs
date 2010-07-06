using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class MethodReferenceExpression : Expression
    {
        public MethodReferenceExpression()
        {
        }
        public MethodReferenceExpression(Expression value, Method method)
        {
            Value = value;
            Method = method;
        }

        private Expression _value;
        public Expression Value
        {
            get { return _value; }
            set { _value = value; }
        }

        private Method _method;
        public Method Method
        {
            get { return _method; }
            set { _method = value; }
        }

    }
}
