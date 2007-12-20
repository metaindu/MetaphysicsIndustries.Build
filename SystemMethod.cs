using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    [SerializationCreatorMethodAttribute("CreateSystemMethodForDeserialization")]
    public class SystemMethod : Method
    {
        public static SystemMethod GetSystemMethod(System.Type parentType, MethodInfo method)
        {
            if (SystemMethods.ContainsKey(method))
            {
                return SystemMethods[method];
            }

            SystemMethod newMethod = new SystemMethod(method);
            SystemMethods[method] = newMethod;
            newMethod.ParentType = SystemType.GetSystemType(parentType);
            return newMethod;
        }

        public static ISerializable CreateSystemMethodForDeserialization(IEnumerable<string> lines)
        {
            StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
            KeyValuePair<System.Type, MethodInfo> pair = ParseMethodName(enu.GetNext());
            return GetSystemMethod(pair.Key, pair.Value);
        }

        public static KeyValuePair<System.Type, MethodInfo> ParseMethodName(string methodString)
        {
            string[] strings = methodString.Split(',');
            if (string.IsNullOrEmpty(strings[strings.Length - 1]))
            {
                Array.Resize(ref strings, strings.Length - 1);
            }

            string parentTypeName = Serializer.UnMakeHex(strings[0]);
            string methodName = Serializer.UnMakeHex(strings[1]);
            System.Type parentType = Serializer.ParseTypeName(parentTypeName);

            if (strings.Length < 2)
            {
                throw new InvalidOperationException("invalid number of parameters");
            }
            //else if (strings.Length == 2)
            //{
            //    return new KeyValuePair<System.Type, MethodInfo>(parentType, parentType.GetMethod(methodName));
            //}

            System.Type[] parameterTypes = new System.Type[strings.Length - 2];

            int i;
            for (i = 2; i < strings.Length; i++)
            {
                string parameterTypeName = Serializer.UnMakeHex(strings[i]);
                parameterTypes[i - 2] = Serializer.ParseTypeName(parameterTypeName);
            }

            return new KeyValuePair<System.Type, MethodInfo>(parentType, parentType.GetMethod(methodName, parameterTypes));
        }

        public override void Serialize(SerializationContext ser)
        {
            ser.WriteLine(FormatMethodName((ParentType as SystemType).InternalType, InternalMethod));
        }

        public string FormatMethodName(System.Type parentType, MethodInfo methodInfo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, true)));
            sb.Append(",");
            sb.Append(Serializer.MakeHex(methodInfo.Name));
            sb.Append(",");
            foreach (ParameterInfo pi in methodInfo.GetParameters())
            {
                sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType, true)));
                sb.Append(",");
            }
            return sb.ToString();

        }

        public override void Deserialize(DeserializationContext des)
        {
        }

        private static Dictionary<MethodInfo, SystemMethod> _systemMethods = new Dictionary<MethodInfo, SystemMethod>();
        protected static Dictionary<MethodInfo, SystemMethod> SystemMethods
        {
            get { return _systemMethods; }
        }

        protected SystemMethod(MethodInfo internalMethod)
        {
            if (internalMethod == null) { throw new ArgumentNullException("internalMethod"); }

            Parameters = null;
            LocalVars = null;
            Statements = null;
            ReturnType = null;

            _internalMethod = internalMethod;
        }

        public MethodInfo InternalMethod
        {
            get
            {
                return _internalMethod;
            }
        }

        public override string Name
        {
            get
            {
                return InternalMethod.Name;
            }
        }

        public override MethodParameterOrderedChildrenCollection Parameters
        {
            get
            {
                if (base.Parameters == null)
                {
                    MethodParameterOrderedChildrenCollection parameters = new MethodParameterOrderedChildrenCollection(this);
                    base.Parameters = parameters;

                    ParameterInfo[] parameterInfos = InternalMethod.GetParameters();
                    foreach (ParameterInfo pi in parameterInfos)
                    {
                        Parameter p = new Parameter(SystemType.GetSystemType(pi.ParameterType), pi.Name);
                        parameters.Add(p);
                    }
                }

                return base.Parameters;
            }
        }

        public override MethodLocalVarChildrenCollection LocalVars
        {
            get
            {
                if (base.LocalVars == null)
                {
                    MethodLocalVarChildrenCollection localVars = new MethodLocalVarChildrenCollection(this);
                    base.LocalVars = localVars;

                    MethodBody body = InternalMethod.GetMethodBody();
                    foreach (LocalVariableInfo lvi in body.LocalVariables)
                    {
                        LocalVar localVar = new LocalVar(SystemType.GetSystemType(lvi.LocalType), "localVar" + lvi.LocalIndex.ToString());
                        localVars.Add(localVar);
                    }
                }

                return base.LocalVars;
            }
        }

        public override IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get
            {
                if (base.Statements == null)
                {
                    base.Statements = new IStatementContainerStatementOrderedChildrenCollection(this);
                }

                return base.Statements;
            }
        }

        public override Type ReturnType
        {
            get
            {
                if (base.ReturnType == null)
                {
                    base.ReturnType = SystemType.GetSystemType(InternalMethod.ReturnType);
                } 

                return base.ReturnType;
            }
            set
            {
            }
        }

        private MethodInfo _internalMethod;
    }
}
