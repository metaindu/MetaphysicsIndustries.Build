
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
    [SerializationCreatorMethodAttribute("CreateSystemTypeForDeserialization")]
	public class SystemType : Type
	{
        public static SystemType GetSystemType(System.Type type)
        {
            if (SystemTypes.ContainsKey(type))
            {
                return SystemTypes[type];
            }

            SystemType newType = new SystemType(type);
            SystemTypes[type] = newType;
            return newType;
        }

        public static ISerializable CreateSystemTypeForDeserialization(IEnumerable<string> lines)
        {
            StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
            return GetSystemType(Serializer.ParseTypeName(enu.GetNext()));
        }

        public override void Serialize(SerializationContext ser)
        {
            ser.WriteLine(Serializer.FormatTypeName(InternalType, true));
        }

        public override void Deserialize(DeserializationContext des)
        {
        }

        private static Dictionary<System.Type, SystemType> _systemTypes = new Dictionary<System.Type,SystemType>();
	    protected static Dictionary<System.Type, SystemType> SystemTypes
	    {
	      get { return _systemTypes; }
	    }

		protected SystemType(System.Type internalType)
		{
            Methods = null;
            Properties = null;
            Events = null;
            Fields = null;

			if (internalType == null) { throw new ArgumentNullException("type"); }
			_internalType = internalType;
		}

        //public SystemType()
        //{
        //    _internalType = typeof(void);
        //}

        //public  void Dispose()
        //{
			
        //}

		public System.Type InternalType
		{
			get
			{
				return _internalType;
			}
		}

        public override string Name
		{
			get
			{
                //if (InternalType == null) { return "void"; }
                //if (InternalType == typeof(void)) { return "void"; }
                //if (InternalType == typeof(bool)) { return "bool"; }
                //if (InternalType == typeof(char)) { return "char"; }
                //if (InternalType == typeof(sbyte)) { return "unsigned char"; }
                //if (InternalType == typeof(short)) { return "short"; }
                //if (InternalType == typeof(UInt16)) { return "unsigned short"; }
                //if (InternalType == typeof(int)) { return "int"; }
                //if (InternalType == typeof(UInt32)) { return "unsigned int"; }
                //if (InternalType == typeof(Int64)) { return "__int64"; }
                //if (InternalType == typeof(UInt64)) { return "unsigned __int64"; }
                //if (InternalType == typeof(float)) { return "float"; }
                //if (InternalType == typeof(double)) { return "double"; }
				
				
				return InternalType.Name;
			}
		}

        //public override string NameForDeclaration
        //{
        //    get
        //    {
        //        string	s;
        //        s = NameForRvalue;
        //        if (InternalType != null)
        //        {
        //            if (InternalType.IsClass ||
        //                InternalType.IsInterface ||
        //                InternalType.IsByRef)
        //            {
        //                s += "";
        //            }
        //            else if (InternalType.IsPointer)
        //            {
        //                s += "*";
        //            }
        //        }
        //        return s;
        //    }
        //}

        public override string NamespaceName
		{
			get
			{
				if (InternalType != null)
				{
					return string.Join(".", InternalType.Namespace.Split(System.Type.Delimiter));
				}
				else
				{
					return string.Empty;
				}
			}
		}

        public override TypeMethodChildrenCollection  Methods
        {
	        get 
	        {
                if (base.Methods == null)
                {
                    TypeMethodChildrenCollection methods = new TypeMethodChildrenCollection(this);

                    base.Methods = methods;

                    MethodInfo[] systemMethods = InternalType.GetMethods();
                    foreach (MethodInfo mi in systemMethods)
                    {
                        SystemMethod m = SystemMethod.GetSystemMethod(InternalType, mi);


                        //m.Name = mi.Name;
                        //m.ReturnType = SystemType.GetSystemType(mi.ReturnType);

                        //ParameterInfo[] systemParams = mi.GetParameters();
                        //foreach (ParameterInfo pi in systemParams)
                        //{
                        //    Parameter p = new Parameter(SystemType.GetSystemType(pi.ParameterType), pi.Name);
                        //    m.Parameters.Add(p);
                        //}

                        methods.Add(m);
                    }
                }

                return base.Methods;
	        }
        }

        public override TypePropertyChildrenCollection Properties
        {
            get
            {
                if (base.Properties == null)
                {
                    TypePropertyChildrenCollection props = new TypePropertyChildrenCollection(this);
                    base.Properties = props;

                    PropertyInfo[] systemProperties = InternalType.GetProperties();
                    foreach (PropertyInfo pi in systemProperties)
                    {
                        SystemProperty p = SystemProperty.GetSystemProperty(InternalType, pi);
                        props.Add(p);
                    }
                }

                return base.Properties;
            }
        }

        public override TypeEventChildrenCollection Events
        {
            get
            {
                if (base.Events == null)
                {
                    TypeEventChildrenCollection evs = new TypeEventChildrenCollection(this);
                    base.Events = evs;

                    EventInfo[] eventInfos = InternalType.GetEvents();
                    foreach (EventInfo ei in eventInfos)
                    {
                        SystemEvent ev = SystemEvent.GetSystemEvent(InternalType, ei);
                        evs.Add(ev);
                    }
                }

                return base.Events;
            }
        }

        public override TypeFieldChildrenCollection Fields
        {
            get
            {
                if (base.Fields == null)
                {
                    TypeFieldChildrenCollection fields = new TypeFieldChildrenCollection(this);
                    base.Fields = fields;

                    FieldInfo[] fieldInfos = InternalType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    foreach (FieldInfo fi in fieldInfos)
                    {
                        SystemField field = SystemField.GetSystemField(InternalType, fi);
                        fields.Add(field);
                    }
                }

                return base.Fields;
            }
        }

        //protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //    //_internalType = Serializer.ParseTypeName(lines.GetNext());
        //}

        //protected override void InternalSerialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Serializer.FormatTypeName(InternalType));
        //}

		private  System.Type _internalType;
	}
}
