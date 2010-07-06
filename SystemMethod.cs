using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    //[CustomInstantiationAttribute("CreateSystemMethodForDeserialization")]
    public class SystemMethod : Method, ISystemMethod
    {
        public static SystemMethod GetSystemMethod(System.Type parentType, MethodInfo method)
        {
            if (SystemMethods.ContainsKey(method))
            {
                return SystemMethods[method];
            }

            SystemMethod newMethod = new SystemMethod(method);
            //SystemMethods[method] = newMethod;
            newMethod.ParentType = SystemType.GetSystemType(parentType);
            return newMethod;
        }

        //public static SystemMethod CreateSystemMethodForDeserialization(Deserializer des, IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    KeyValuePair<System.Type, MethodInfo> pair = ParseMethodName(enu.GetNext());
        //    return GetSystemMethod(pair.Key, pair.Value);
        //}

        //public static KeyValuePair<System.Type, MethodInfo> ParseMethodName(string methodString)
        //{
        //    string[] strings = methodString.Split(',');
        //    if (string.IsNullOrEmpty(strings[strings.Length - 1]))
        //    {
        //        Array.Resize(ref strings, strings.Length - 1);
        //    }

        //    string parentTypeName = Serializer.UnMakeHex(strings[0]);
        //    string methodName = Serializer.UnMakeHex(strings[1]);
        //    System.Type parentType = Serializer.ParseTypeNameS(parentTypeName);

        //    if (strings.Length < 2)
        //    {
        //        throw new InvalidOperationException("invalid number of parameters");
        //    }
        //    //else if (strings.Length == 2)
        //    //{
        //    //    return new KeyValuePair<System.Type, MethodInfo>(parentType, parentType.GetMethod(methodName));
        //    //}

        //    System.Type[] parameterTypes = new System.Type[strings.Length - 2];

        //    int i;
        //    for (i = 2; i < strings.Length; i++)
        //    {
        //        string parameterTypeName = Serializer.UnMakeHex(strings[i]);
        //        parameterTypes[i - 2] = Serializer.ParseTypeNameS(parameterTypeName);
        //    }

        //    return new KeyValuePair<System.Type, MethodInfo>(parentType, parentType.GetMethod(methodName, parameterTypes));
        //}

        //public override void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(FormatMethodName((ParentType as ISystemType).InternalType, InternalMethod));
        //}

        //public string FormatMethodName(System.Type parentType, MethodInfo methodBase)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, ProjectElement.DecideAssemblyVersion)));
        //    sb.Append(",");
        //    sb.Append(Serializer.MakeHex(methodBase.Name));
        //    sb.Append(",");
        //    foreach (ParameterInfo pi in methodBase.GetParameters())
        //    {
        //        sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType, ProjectElement.DecideAssemblyVersion)));
        //        sb.Append(",");
        //    }
        //    return sb.ToString();

        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        private static Dictionary<MethodInfo, SystemMethod> _systemMethods = new Dictionary<MethodInfo, SystemMethod>();
        protected static Dictionary<MethodInfo, SystemMethod> SystemMethods
        {
            get { return _systemMethods; }
        }

        protected SystemMethod(MethodInfo internalMethod)
        {
            if (internalMethod == null) { throw new ArgumentNullException("internalMethod"); }

            SystemMethods[internalMethod] = this;
            _internalMethod = internalMethod;

            ExtractMethodInfo(this);

            //ExtractParameters();
            //ExtractLocalVars();
            //Statements = null;
            //ExtractReturnType();
            //base.ReturnType = SystemType.GetSystemType2(InternalMethod.ReturnType);
        }

        private MethodInfo _internalMethod;






        public static void ExtractMethodInfo(ISystemMethod systemMethod)
        {
            //InternalMethod
            MethodInfo internalMethod = systemMethod.InternalMethod;

            ExtractMethodBase(systemMethod);
        }

        public static void ExtractMethodBase(ISystemMethodBase systemMethod)
        {
            MethodBase internalMethodBase = systemMethod.InternalMethodBase;

            //Name
            systemMethod.SetName(SystemType.FilterGenericName(internalMethodBase.Name));

            //Accessibility
            MemberAccessibility access;
            if (internalMethodBase.IsAssembly)
            {
                access = MemberAccessibility.Internal;
            }
            else if (internalMethodBase.IsPublic)
            {
                access = MemberAccessibility.Public;
            }
            else if (internalMethodBase.IsPrivate)
            {
                access = MemberAccessibility.Private;
            }
            else if (internalMethodBase.IsFamilyAndAssembly)
            {
                access = MemberAccessibility.ProtectedPrivate;
            }
            else if (internalMethodBase.IsFamilyOrAssembly)
            {
                access = MemberAccessibility.PublicProtected;
            }
            else if (internalMethodBase.IsFamily)
            {
                access = MemberAccessibility.Protected;
            }
            else
            {
                throw new InvalidOperationException("Unknown method accessibility");
            }
            systemMethod.SetAccessibility(access);

            //ParentType
            systemMethod.SetParentType(SystemType.GetSystemType(internalMethodBase.ReflectedType));

            //IsStatic
            systemMethod.SetIsStatic(internalMethodBase.IsStatic);

            //IsSealed
            systemMethod.SetIsSealed(internalMethodBase.IsFinal);

            //IsVirtual
            systemMethod.SetIsVirtual(internalMethodBase.IsVirtual);

            //IsAbstract
            systemMethod.SetIsAbstract(internalMethodBase.IsAbstract);

            //IsOverridden?

            //IsExplicitInterfaceImplementation?

            //other
            systemMethod.SetReturnType(null);
            systemMethod.SetParameters(null);
            systemMethod.SetLocalVars(null);
            systemMethod.SetStatements(null);
        }

        public static void ExtractParameters(ISystemMethodBase systemMethod)
        {
            ParameterInfo[] parameterInfos = systemMethod.InternalMethodBase.GetParameters();
            MethodParameterOrderedChildrenCollection parameters = new MethodParameterOrderedChildrenCollection((Method)(systemMethod));

            systemMethod.SetParameters(parameters);

            foreach (ParameterInfo pi in parameterInfos)
            {
                Parameter prop = 
                    new Parameter(
                        SystemType.GetSystemType(pi.ParameterType), 
                        pi.Name,
                        (pi.Attributes == ParameterAttributes.Out),
                        pi.ParameterType.IsByRef);
                parameters.Add(prop);
            }

        }

        private static Type ExtractReturnType(ISystemMethod systemMethod)
        {
            return SystemType.GetSystemType(systemMethod.InternalMethod.ReturnType);
        }

        public static void ExtractMethodBody(ISystemMethodBase systemMethod)
        {
            MethodBody body = systemMethod.InternalMethodBase.GetMethodBody();

            if (body != null)
            {
                ExtractLocalVars(systemMethod, body);
                ExtractStatements(systemMethod, body);
            }
            else
            {
                systemMethod.SetLocalVars(new MethodLocalVarChildrenCollection((Method)systemMethod));
                systemMethod.SetStatements(new IStatementContainerStatementOrderedChildrenCollection((Method)systemMethod));

                Debug.WriteLine("body is null in SystemMethod.ExtractMethodBody: " + systemMethod.InternalMethodBase.ReflectedType.Name + "." + systemMethod.InternalMethodBase.Name);
            }
        }

        protected static void ExtractStatements(ISystemMethodBase systemMethod, MethodBody methodBody)
        {
            IStatementContainerStatementOrderedChildrenCollection statements = new IStatementContainerStatementOrderedChildrenCollection((Method)systemMethod);
            
            systemMethod.SetStatements(statements);

            //throw new NotImplementedException();
        }

        private static void ExtractLocalVars(ISystemMethodBase systemMethod, MethodBody methodBody)
        {
            MethodLocalVarChildrenCollection localVars = new MethodLocalVarChildrenCollection((Method)systemMethod);

            systemMethod.SetLocalVars(localVars);

            //foreach (LocalVariableInfo lvi in methodBody.LocalVariables)
            //{
            //    LocalVar localVar = new LocalVar(SystemType.GetSystemType2(lvi.LocalType), "localVar" + lvi.LocalIndex.ToString());
            //    localVars.Add(localVar);
            //}
        }



        #region ISystemMethod Members

        public MethodInfo InternalMethod
        {
            get { return _internalMethod; }
            protected set { _internalMethod = value; }
        }

        public MethodBase InternalMethodBase
        {
            get { return InternalMethod; }
        }

        public override string Name
        {
            get { return base.Name; }
            set { }
        }

        public override MemberAccessibility Accessibility
        {
            get { return base.Accessibility; }
            set { }
        }

        public override Type ParentType
        {
            get { return base.ParentType; }
            set { }
        }

        public override bool IsStatic
        {
            get { return base.IsStatic; }
            set { }
        }

        public override bool IsSealed
        {
            get { return base.IsSealed; }
            set { }
        }

        public override bool IsVirtual
        {
            get { return base.IsVirtual; }
            set { }
        }

        public override bool IsAbstract
        {
            get { return base.IsAbstract; }
            set { }
        }

        public override bool IsOverridden
        {
            get { return base.IsOverridden; }
            set { }
        }

        public override bool IsExplicitInterfaceImplementation
        {
            get { return base.IsExplicitInterfaceImplementation; }
            set { }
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

        public override Type ReturnType
        {
            get
            {
                if (base.ReturnType == null)
                {
                    base.ReturnType = ExtractReturnType(this);
                }

                return base.ReturnType;
            }
            set { }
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


        //#region ICustomSerialization Members

        //public void Deserialize(IEnumerable<string> lines)
        //{
        //}

        //public IEnumerable<string> Serialize()
        //{
        //    return new string[] { FormatMethodName((ParentType as ISystemType).InternalType, InternalMethod) };
        //}

        //#endregion
    }
}
