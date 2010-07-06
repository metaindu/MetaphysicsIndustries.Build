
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
        public static Type GetSystemType(System.Type type)
        {
            if (SystemTypeCache.ContainsKey(type))
            {
                return SystemTypeCache[type];
            }

            Build.Type ret = null;

            if (type.IsArray)
            {
                Build.Type elementType = GetSystemType(type.GetElementType());

                ret = ArrayOfType.GetArrayOfType(elementType, type.GetArrayRank());
            }
            else if (type.IsGenericParameter)
            {
                ret = SystemGenericTypeParameter.GetSystemGenericTypeParameter(type);
            }
            else
            {
                //if (type.IsGenericType)
                //{
                //    List<Type> genericTypeArguments = new List<Type>();

                //    System.Type[] args = type.GetGenericArguments();
                //    foreach (System.Type arg in args)
                //    {
                //        genericTypeArguments.Add(SystemType.GetSystemType(arg));
                //    }

                //    if (type.IsGenericTypeDefinition)
                //    {
                //        ret = GetSystemTypeByKind(type);

                //        //ret.GenericTypeArguments.AddRange(genericTypeArguments);
                //    }
                //    else
                //    {
                //        System.Type genTypeDef = type.GetGenericTypeDefinition();

                //        Build.Type buildGenTypeDef = SystemType.GetSystemType(genTypeDef);

                //        ret = Build.Type.MakeConstructedType(buildGenTypeDef, genericTypeArguments);
                //    }
                //}
                //else
                //{
                    ret = GetSystemTypeByKind(type);
                //}
            }

            SystemTypeCache[type] = ret;

            return ret;
        }



        private static Build.Type GetSystemTypeByKind(System.Type type)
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
                ret = SystemEnum.GetSystemEnumType(type);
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

        private static Dictionary<System.Type, Type> _systemTypeCache = new Dictionary<System.Type, Type>();
        protected static Dictionary<System.Type, Type> SystemTypeCache
        {
            get { return _systemTypeCache; }
        }

        public static void ExtractMethods(ISystemType type)
        {
            type.Methods.Clear();
            MethodInfo[] methodInfos = type.InternalType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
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

        public static Type[] ExtractGenericTypeArguments(ISystemType type)
        {
            //throw new NotImplementedException();

            System.Type[] args = type.InternalType.GetGenericArguments();
            List<Type> args2 = new List<Type>();

            foreach (System.Type t in args)
            {
                args2.Add(SystemType.GetSystemType(t));
            }

            return args2.ToArray();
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
            SystemClass baseClass = (SystemClass)SystemType.GetSystemType(type.InternalType.BaseType);
            type.SetBaseClass(baseClass);
        }

        public static void ExtractInheritedInterfaces(ISystemType type)
        {
            type.InheritedInterfaces.Clear();
            foreach (System.Type ii in type.InternalType.GetInterfaces())
            {
                type.InheritedInterfaces.Add((SystemInterface)SystemType.GetSystemType(ii));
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
	}
}
