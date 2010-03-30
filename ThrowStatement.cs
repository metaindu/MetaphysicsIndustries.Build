using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build
{
    public class ThrowStatement :Statement,IExpressionContainer
    {
        public ThrowStatement()
            : this(null)
        {
        }
        public ThrowStatement(Expression value)
        {
            _value = value;
        }

        private Expression _value;
        public Expression Value
        {
            get { return _value; }
            set { _value = value; }
        }

    }
}
