using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public class SystemConstructor : Constructor, ISystemConstructor
    {
        public static SystemConstructor GetSystemConstructor(ConstructorInfo constructorInfo)
        {
            if (constructorInfo == null) { throw new ArgumentNullException("constructorInfo"); }

            if (SystemConstructors.ContainsKey(constructorInfo))
            {
                return SystemConstructors[constructorInfo];
            }

            //generic type?

            return new SystemConstructor(constructorInfo);
        }

        protected static Dictionary<ConstructorInfo, SystemConstructor> SystemConstructors = new Dictionary<ConstructorInfo, SystemConstructor>();

        protected SystemConstructor(ConstructorInfo internalConstructorInfo)
        {
            _internalConstructorInfo = internalConstructorInfo;

            SystemConstructors[internalConstructorInfo] = this;

            SystemMethod.ExtractMethodBase(this);

            //throw new NotImplementedException();

            //Methods = null;
            //Properties = null;
            //Events = null;
            //Fields = null;
            ////GenericTypeArguments = null;
            //base.BaseClass = null;
            //InheritedInterfaces = null;
            //Constructors = null;
            //SetStaticConstructor(null);

            //SystemType.ExtractTypeInfo(this);
        }

        private ConstructorInfo _internalConstructorInfo;
        public ConstructorInfo InternalConstructorInfo
        {
            get { return _internalConstructorInfo; }
        }

        public override MemberAccessibility Accessibility
        {
            get { return base.Accessibility; }
            set { }
        }

        public override MethodLocalVarChildrenCollection LocalVars
        {
            get
            {
                if (base.LocalVars == null)
                {
                    SystemMethod.ExtractMethodBody(this);
                }

                return base.LocalVars;
            }
        }

        public override MethodParameterOrderedChildrenCollection Parameters
        {
            get
            {
                if (base.Parameters == null)
                {
                    SystemMethod.ExtractParameters(this);
                }

                return base.Parameters;
            }
            protected set
            {
            }
        }

        public override IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get
            {
                if (base.Statements == null)
                {
                    SystemMethod.ExtractMethodBody(this);
                }

                return base.Statements;
            }
        }




        #region ISystemConstructor Members

        ConstructorInfo ISystemConstructor.InternalConstructorInfo
        {
            get { return InternalConstructorInfo; }
        }

        #endregion

        #region ISystemMethodBase Members

        MethodBase ISystemMethodBase.InternalMethodBase
        {
            get { return InternalConstructorInfo; }
        }

        void ISystemMethodBase.SetName(string name)
        {
            base.Name = name;
        }

        void ISystemMethodBase.SetAccessibility(MemberAccessibility accessibility)
        {
            base.Accessibility = accessibility;
        }

        void ISystemMethodBase.SetParentType(Type parentType)
        {
            base.ParentType = parentType;
        }

        void ISystemMethodBase.SetIsStatic(bool isStatic)
        {
            base.IsStatic = isStatic;
        }

        void ISystemMethodBase.SetIsSealed(bool isSealed)
        {
            base.IsSealed = IsSealed;
        }

        void ISystemMethodBase.SetIsVirtual(bool isVirtual)
        {
            base.IsVirtual = isVirtual;
        }

        void ISystemMethodBase.SetIsAbstract(bool isAbstract)
        {
            base.IsAbstract = isAbstract;
        }

        void ISystemMethodBase.SetIsOverridded(bool isOverridded)
        {
            base.IsOverridden = isOverridded;
        }

        void ISystemMethodBase.SetIsExplicitInterfaceImplementation(bool isExplicitInterfaceImplementation)
        {
            base.IsExplicitInterfaceImplementation = isExplicitInterfaceImplementation;
        }

        void ISystemMethodBase.SetReturnType(Type returnType)
        {
            base.ReturnType = returnType;
        }

        void ISystemMethodBase.SetParameters(MethodParameterOrderedChildrenCollection parameters)
        {
            base.Parameters = parameters;
        }

        void ISystemMethodBase.SetStatements(IStatementContainerStatementOrderedChildrenCollection statements)
        {
            base.Statements = statements;
        }

        void ISystemMethodBase.SetLocalVars(MethodLocalVarChildrenCollection localVars)
        {
            base.LocalVars = localVars;
        }

        #endregion
    }
}
