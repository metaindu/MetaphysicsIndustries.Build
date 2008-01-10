
/*****************************************************************************
 *                                                                           *
 *  SystemType.cs                                                            *
 *  6 June 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A wrapper class for System::Type.                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    //[SerializationCreatorMethodAttribute("CreateSystemTypeForDeserialization")]
	public abstract class SystemType : Type
	{
        //static SystemType()
        //{
        //    _systemTypes2 = new Dictionary<System.Type, Type>();
        //}

        //public static SystemType GetSystemType(System.Type type)
        //{
        //    if (SystemTypes.ContainsKey(type))
        //    {
        //        return SystemTypes[type];
        //    }

        //    SystemType newType = new SystemType(type);

        //    return newType;
        //}

        public static Type GetSystemType2(System.Type type)
        {
            if (SystemTypes2.ContainsKey(type))
            {
                return SystemTypes2[type];
            }

            Build.Type ret = null;

            if (type.IsArray)
            {
                Build.Type elementType = GetSystemType2(type.GetElementType());

                ret = ArrayOfType.GetArrayOfType(elementType);
            }
            else if (type.IsGenericParameter)
            {
                ret = SystemGenericTypeParameter.GetSystemGenericTypeParameter(type);
            }
            else
            {
                if (type.IsGenericType)
                {
                    List<Type> genericTypeArguments = new List<Type>();

                    System.Type[] args = type.GetGenericArguments();
                    foreach (System.Type arg in args)
                    {
                        genericTypeArguments.Add(SystemType.GetSystemType2(arg));
                    }

                    if (type.IsGenericTypeDefinition)
                    {
                        ret = GetSystemType2ByKind(type);

                        ret.GenericTypeArguments.AddRange(genericTypeArguments);
                    }
                    else
                    {
                        System.Type genTypeDef = type.GetGenericTypeDefinition();

                        Build.Type buildGenTypeDef = SystemType.GetSystemType2(genTypeDef);

                        ret = Build.Type.MakeConstructedType(buildGenTypeDef, genericTypeArguments);
                    }
                }
                else
                {
                    ret = GetSystemType2ByKind(type);
                }
            }

            SystemTypes2[type] = ret;

            return ret;
        }

        private static Build.Type GetSystemType2ByKind(System.Type type)
        {
            ISystemType ret = null;

            if (type.IsClass)
            {
                ret = SystemClass.GetSystemClass(type);
            }
            else if (type.IsInterface)
            {
                ret = SystemInterface.GetSystemInterface(type);
            }
            else if (type.IsValueType)
            {
                ret = SystemValueType.GetSystemValueType(type);
            }
            else if (type.IsEnum)
            {
                ret = SystemEnumType.GetSystemEnumType(type);
            }
                //curious special cases
            else if (type == typeof(System.Enum))
            {
                ret = SystemClass.GetSystemClass(type, true);
            }
            else
            {
                throw new NotImplementedException();
            }

            //ExtractMethods(ret);
            //ExtractProperties(ret);
            //ExtractEvents(ret);
            //ExtractFields(ret);
            //ExtractGenericTypeParameters(ret, type);

            return (Build.Type)ret;
        }

        //public override ProjectElement BeginClone()
        //{
        //    //if (IsClass)
        //    //{
        //    //    return new Class();
        //    //}
        //    //else if (IsInterface)
        //    //{
        //    //    return new Interface();
        //    //}
        //    //else if (IsEnum)
        //    //{
        //    //    return new EnumType();
        //    //}
        //    ////else if (IsValueType)
        //    ////{
        //    ////    return new ValueType();
        //    ////}
        //    //else if (IsGenericTypeParamter)
        //    //{
        //    //    return new GenericTypeParameter();
        //    //}
        //    ////else if (IsArray)
        //    ////{
        //    ////    return new ArrayOfType();
        //    ////}
        //    ////else if (IsConstructedType)
        //    ////{
        //    ////    return new ConstructedType();
        //    ////}
        //    //else
        //    //{
        //    //    throw new InvalidOperationException();
        //    //}

        //    throw new NotImplementedException();
        //}
        //public override ProjectElement Clone()
        //{
        //    Type dest = (Type)BeginClone();

        //    CloneType(dest, this);

        //    //if (IsClass)
        //    //{
        //    //    //automators
        //    //    //base
        //    //    //foreach (Constructor con in Constructors)
        //    //    //{
        //    //    //    dest.Constructors.Add((Constructor)con.Clone());
        //    //    //}
        //    //    //if (dest.StaticConstructor != null)
        //    //    //{
        //    //    //    dest.StaticConstructor = (StaticConstructor)StaticConstructor.Clone();
        //    //    //}
        //    //}
        //    //else if (IsInterface)
        //    //{
        //    //    //Interface.CloneInterface((Interface)t, 
        //    //}
        //    //else if (IsEnum)
        //    //{
        //    //    //EnumType.CloneEnumType
        //    //}
        //    //else if (IsValueType)
        //    //{
        //    //    //ValueType.CloneValueType
        //    //}
        //    //else if (IsGenericTypeParamter)
        //    //{
        //    //    //GenericTypeParameter.CloneGenericTypeParameter
        //    //}
        //    //else if (IsArray)
        //    //{
        //    //    //ArrayOfType.CloneArrayType
        //    //}

        //    return dest;
        //}

        //public static ISerializable CreateSystemTypeForDeserialization(IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    return GetSystemType2(Serializer.ParseTypeName(enu.GetNext()));
        //}

        //public override void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Serializer.FormatTypeName(InternalType, true));
        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        //private static Dictionary<System.Type, SystemType> _systemTypes = new Dictionary<System.Type, SystemType>();
        //protected static Dictionary<System.Type, SystemType> SystemTypes
        //{
        //    get { return _systemTypes; }
        //}

        private static Dictionary<System.Type, Type> _systemTypes2 = new Dictionary<System.Type, Type>();
        protected static Dictionary<System.Type, Type> SystemTypes2
        {
            get { return _systemTypes2; }
        }

        //protected SystemType(System.Type internalType)
        //{
        //    if (internalType == null) { throw new ArgumentNullException("type"); }

        //    SystemTypes[internalType] = this;
        //    _internalType = internalType;

        //    //ExtractMethods();
        //    //ExtractProperties();
        //    //ExtractEvents();
        //    //ExtractFields();
        //    //ExtractGenericTypeParameters();
        //}

        //public System.Type InternalType
        //{
        //    get
        //    {
        //        return _internalType;
        //    }
        //}

        //public bool IsClass
        //{
        //    get
        //    {
        //        return InternalType.IsClass;
        //    }
        //}

        //public bool IsInterface
        //{
        //    get
        //    {
        //        return InternalType.IsInterface;
        //    }
        //}

        //public bool IsValueType
        //{
        //    get
        //    {
        //        return InternalType.IsValueType;
        //    }
        //}

        //public bool IsEnum
        //{
        //    get
        //    {
        //        return InternalType.IsEnum;
        //    }
        //}

        //public bool IsGenericTypeParamter
        //{
        //    get
        //    {
        //        return InternalType.IsGenericParameter;
        //    }
        //}

        //public bool IsArray
        //{
        //    get
        //    {
        //        return InternalType.IsArray;
        //    }
        //}

        //public bool IsConstructedType
        //{
        //    get
        //    {
        //        return false;
        //    }
        //}





        //public override string Name
        //{
        //    get
        //    {
        //        //if (InternalType == null) { return "void"; }
        //        //if (InternalType == typeof(void)) { return "void"; }
        //        //if (InternalType == typeof(bool)) { return "bool"; }
        //        //if (InternalType == typeof(char)) { return "char"; }
        //        //if (InternalType == typeof(sbyte)) { return "unsigned char"; }
        //        //if (InternalType == typeof(short)) { return "short"; }
        //        //if (InternalType == typeof(UInt16)) { return "unsigned short"; }
        //        //if (InternalType == typeof(int)) { return "int"; }
        //        //if (InternalType == typeof(UInt32)) { return "unsigned int"; }
        //        //if (InternalType == typeof(Int64)) { return "__int64"; }
        //        //if (InternalType == typeof(UInt64)) { return "unsigned __int64"; }
        //        //if (InternalType == typeof(float)) { return "float"; }
        //        //if (InternalType == typeof(double)) { return "double"; }
				
				
        //        return InternalType.Name;
        //    }
        //}

        //public override string NamespaceName
        //{
        //    get
        //    {
        //        if (InternalType != null)
        //        {
        //            return string.Join(".", InternalType.Namespace.Split(System.Type.Delimiter));
        //        }
        //        else
        //        {
        //            return string.Empty;
        //        }
        //    }
        //}

        public static void ExtractMethods(ISystemType type)
        {
            type.Methods.Clear();
            MethodInfo[] methodInfos = type.InternalType.GetMethods();
            foreach (MethodInfo mi in methodInfos)
            {
                SystemMethod systemMethod = SystemMethod.GetSystemMethod(type.InternalType, mi);
                type.Methods.Add(systemMethod);
            }
        }

        public static void ExtractProperties(ISystemType type)
        {
            type.Properties.Clear();
            PropertyInfo[] propertyInfos = type.InternalType.GetProperties();
            foreach (PropertyInfo pi in propertyInfos)
            {
                SystemProperty systemProperty = SystemProperty.GetSystemProperty(type.InternalType, pi);
                type.Properties.Add(systemProperty);
            }
        }

        public static void ExtractEvents(ISystemType type)
        {
            type.Events.Clear();
            EventInfo[] eventInfos = type.InternalType.GetEvents();
            foreach (EventInfo ei in eventInfos)
            {
                SystemEvent systemEvent = SystemEvent.GetSystemEvent(type.InternalType, ei);
                type.Events.Add(systemEvent);
            }
        }

        public static void ExtractFields(ISystemType type)
        {
            type.Fields.Clear();
            FieldInfo[] fieldInfos = type.InternalType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (FieldInfo fi in fieldInfos)
            {
                SystemField systemField = SystemField.GetSystemField(type.InternalType, fi);
                type.Fields.Add(systemField);
            }
        }

        public static void ExtractGenericTypeArguments(ISystemType type)
        {
            throw new NotImplementedException();

            //System.Type[] args = InternalType.GetGenericArguments();

            //foreach (System.Type t in args)
            //{
            //}
        }

        public static void ExtractTypeInfo(ISystemType type)
        {
            //name
            type.SetName(FilterGenericName(type.InternalType.Name));

            //description

            //visibility
            type.SetVisiblity(type.InternalType.IsVisible ? TypeVisibility.Public : TypeVisibility.Private);

            //namespace
            //probably SystemNamespace
        }

        public static string FilterGenericName(string name)
        {
            return System.Text.RegularExpressions.Regex.Replace(name, @"\`\d+$", "");
        }

        public static void ExtractBaseClass(ISystemType type)
        {
            SystemClass baseClass = (SystemClass)SystemType.GetSystemType2(type.InternalType.BaseType);
            type.SetBaseClass(baseClass);
        }

        public static void ExtractInheritedInterfaces(ISystemType type)
        {
            type.InheritedInterfaces.Clear();
            foreach (System.Type ii in type.InternalType.GetInterfaces())
            {
                type.InheritedInterfaces.Add((SystemInterface)SystemType.GetSystemType2(ii));
            }
        }

        public static void ExtractConstructors(ISystemType type)
        {
            type.Constructors.Clear();
            foreach (ConstructorInfo ci in type.InternalType.GetConstructors())
            {
                type.Constructors.Add(SystemConstructor.GetSystemConstructor(ci));
            }
        }

        public static void ExtractStaticConstructor(ISystemType type)
        {
            throw new NotImplementedException();
        }

        public static void ExtractDisposer(ISystemType type)
        {
            throw new NotImplementedException();
        }






        //private void ExtractMethods()
        //{
        //    MethodInfo[] systemMethods = InternalType.GetMethods();
        //    foreach (MethodInfo mi in systemMethods)
        //    {
        //        SystemMethod m = SystemMethod.GetSystemMethod(InternalType, mi);
        //        Methods.Add(m);
        //    }
        //}

        //private void ExtractProperties()
        //{
        //    PropertyInfo[] systemProperties = InternalType.GetProperties();
        //    foreach (PropertyInfo pi in systemProperties)
        //    {
        //        SystemProperty p = SystemProperty.GetSystemProperty(InternalType, pi);
        //        Properties.Add(p);
        //    }
        //}

        //private void ExtractEvents()
        //{
        //    EventInfo[] eventInfos = InternalType.GetEvents();
        //    foreach (EventInfo ei in eventInfos)
        //    {
        //        SystemEvent ev = SystemEvent.GetSystemEvent(InternalType, ei);
        //        Events.Add(ev);
        //    }
        //}

        //private void ExtractFields()
        //{
        //    FieldInfo[] fieldInfos = InternalType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        //    foreach (FieldInfo fi in fieldInfos)
        //    {
        //        SystemField field = SystemField.GetSystemField(InternalType, fi);
        //        Fields.Add(field);
        //    }
        //}

        //private void ExtractGenericTypeParameters()
        //{
        //    System.Type[] args = InternalType.GetGenericArguments();

        //    foreach (System.Type t in args)
        //    {
        //    }
        //}

        //private  System.Type _internalType;

        //private static Type _voidType = SystemType.GetSystemType2(typeof(void));
        //public static Type VoidType
        //{
        //    get { return _voidType; }
        //}

        //private static Type _objectType = SystemType.GetSystemType2(typeof(System.Object));
        //public static Type ObjectType
        //{
        //    get { return _objectType; }
        //}

        //private static Class _valueType;// = (Class)SystemType.GetSystemType2(typeof(System.ValueType));
        //public static Class ValueType
        //{
        //    get { return _valueType; }
        //}

        //private static Class _enumType;// = (Class)SystemType.GetSystemType2(typeof(System.Enum));
        //public static Class EnumType
        //{
        //    get { return _enumType; }
        //}
	}
}
