using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class SystemMethodAutomator : Method//, ISerializable
    {
        public static SystemMethodAutomator GetSystemMethodAutomator(System.Type parentType, MethodInfo method)
        {
            if (SystemMethodAutomators.ContainsKey(method))
            {
                return SystemMethodAutomators[method];
            }

            SystemMethodAutomator newMethod = new SystemMethodAutomator(method);
            SystemMethodAutomators[method] = newMethod;
            newMethod.ParentType = SystemType.GetSystemType(parentType);
            return newMethod;
        }

        //public static ISerializable CreateSystemMethodAutomatorForDeserialization(IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    KeyValuePair<System.Type, MethodInfo> pair = ParseMethodName(enu.GetNext());
        //    return GetSystemMethodAutomator(pair.Key, pair.Value);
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

        //public string FormatMethodName(System.Type parentType, MethodInfo methodInfo)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, ProjectElement.DecideAssemblyVersion)));
        //    sb.Append(",");
        //    sb.Append(Serializer.MakeHex(methodInfo.Name));
        //    sb.Append(",");
        //    foreach (ParameterInfo pi in methodInfo.GetParameters())
        //    {
        //        sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType, ProjectElement.DecideAssemblyVersion)));
        //        sb.Append(",");
        //    }
        //    return sb.ToString();

        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        private static Dictionary<MethodInfo, SystemMethodAutomator> _systemMethodAutomators = new Dictionary<MethodInfo, SystemMethodAutomator>();
        protected static Dictionary<MethodInfo, SystemMethodAutomator> SystemMethodAutomators
        {
            get { return _systemMethodAutomators; }
        }

        protected SystemMethodAutomator(MethodInfo internalMethod)
        {
            if (internalMethod == null) { throw new ArgumentNullException("internalMethod"); }

            ExtractParameters();
            ExtractLocalVars();
            Statements = null;
            ExtractReturnType();

            _internalMethod = internalMethod;
        }

        public override ProjectElement BeginClone()
        {
            throw new NotImplementedException();
        }
        public override ProjectElement Clone()
        {
            throw new NotImplementedException();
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

        //public override MethodParameterOrderedChildrenCollection Parameters
        //{
        //    get
        //    {
        //        if (base.Parameters == null)
        //        {
        //            MethodParameterOrderedChildrenCollection parameters = new MethodParameterOrderedChildrenCollection(this);
        //            base.Parameters = parameters;

        //            ExtractParameters(parameters);
        //        }

        //        return base.Parameters;
        //    }
        //}

        private void ExtractParameters()
        {
            ParameterInfo[] parameterInfos = InternalMethod.GetParameters();
            foreach (ParameterInfo pi in parameterInfos)
            {
                Parameter p = new Parameter(SystemType.GetSystemType(pi.ParameterType), pi.Name);
                Parameters.Add(p);
            }
        }

        //public override MethodLocalVarChildrenCollection LocalVars
        //{
        //    get
        //    {
        //        if (base.LocalVars == null)
        //        {
        //            MethodLocalVarChildrenCollection localVars = new MethodLocalVarChildrenCollection(this);
        //            base.LocalVars = localVars;
        //            ExtractLocalVars();
        //        }
        //
        //        return base.LocalVars;
        //    }
        //}

        private void ExtractLocalVars()
        {
            MethodBody body = InternalMethod.GetMethodBody();
            foreach (LocalVariableInfo lvi in body.LocalVariables)
            {
                LocalVar localVar = new LocalVar(SystemType.GetSystemType(lvi.LocalType), "localVar" + lvi.LocalIndex.ToString());
                LocalVars.Add(localVar);
            }
        }

        //public override IStatementContainerStatementOrderedChildrenCollection Statements
        //{
        //    get
        //    {
        //        if (base.Statements == null)
        //        {
        //            base.Statements = new IStatementContainerStatementOrderedChildrenCollection(this);
        //        }

        //        return base.Statements;
        //    }
        //}

        private void ExtractStatements()
        {
            //get IlStatements from method body
            //devise statements from ilstatements
        }

        public override Type ReturnType
        {
            get
            {
                //if (base.ReturnType == null)
                //{
                //    ExtractReturnType();
                //} 

                return base.ReturnType;
            }
            set
            {
            }
        }

        private void ExtractReturnType()
        {
            base.ReturnType = SystemType.GetSystemType(InternalMethod.ReturnType);
        }

        private MethodInfo _internalMethod;
    }
}
