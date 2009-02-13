using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class LocalVar : Variable
    {
        public LocalVar()
            : this(null, string.Empty, null)
        {
        }

        public LocalVar(Type type, string name)
            : this(type, name, null)
        {
        }

        public LocalVar(Type type, string name, Expression initialization)
            : base(type, name)
        {
            _initialization = initialization;
        }

        //public override ProjectElement BeginClone()
        //{
        //    return new LocalVar();
        //}
        public override ProjectElement Clone()
        {
            LocalVar dest = (LocalVar)base.Clone();

            CloneLocalVar(dest, this);

            return dest;
        }
        protected static void CloneLocalVar(LocalVar dest, LocalVar source)
        {
            dest.GenerateDeclaration = source.GenerateDeclaration;
        }


        public override Method ParentMethod
        {
            set
            {
                if (ParentMethod != value)
                {
                    if (ParentMethod != null)
                    {
                        ParentMethod.LocalVars.Remove(this);
                    }
                    base.ParentMethod = value;
                    if (ParentMethod != null)
                    {
                        ParentMethod.LocalVars.Add(this);
                    }
                }
            }
        }

        private bool _generateDeclaration = true;
        public bool GenerateDeclaration
        {
            get { return _generateDeclaration; }
            set { _generateDeclaration = value; }
        }

        private Expression _initialization;
        public Expression Initialization
        {
            get { return _initialization; }
            set { _initialization = value; }
        }


    }
}
