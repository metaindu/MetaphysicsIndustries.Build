using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class CSharpRenderContext
    {
        private Set<Namespace> _usings = new Set<Namespace>();
        public Set<Namespace> Usings
        {
            get { return _usings; }
        }

        private Build.Type _currentType;
        public Build.Type CurrentType
        {
            get { return _currentType; }
            set { _currentType = value; }
        }

        private Method _currentMethod;
        public Method CurrentMethod
        {
            get { return _currentMethod; }
            set { _currentMethod = value; }
        }

        private Statement _currentStatement;
        public Statement CurrentStatement
        {
            get { return _currentStatement; }
            set { _currentStatement = value; }
        }

        private Expression _currentExpression;
        public Expression CurrentExpression
        {
            get { return _currentExpression; }
            set { _currentExpression = value; }
        }

    }
}
