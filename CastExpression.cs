//June 28, 2010

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class CastExpression : Expression
    {
        public CastExpression()
        {
        }
        public CastExpression(Type type, Expression value)
        {
            Type = type;
            Value = value;
        }

        private Type _type;
        public Type Type
        {
            get { return _type; }
            set { _type = value; }
        }

        private Expression _value;
        public Expression Value
        {
            get { return _value; }
            set { _value = value; }
        }
    }
}
