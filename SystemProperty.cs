using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    //[CustomInstantiationAttribute("CreateSystemPropertyForDeserialization")]
    public class SystemProperty : Property//, ICustomSerialization
    {
        public static SystemProperty GetSystemProperty(System.Type parentType, PropertyInfo property)
        {
            if (SystemProperties.ContainsKey(property))
            {
                return SystemProperties[property];
            }

            SystemProperty newProperty = new SystemProperty(property);
            SystemProperties[property] = newProperty;
            newProperty.ParentType = SystemType.GetSystemType(parentType);
            return newProperty;
        }

        //public static SystemProperty CreateSystemPropertyForDeserialization(Deserializer des, IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    KeyValuePair<System.Type, PropertyInfo> pair = ParsePropertyName(enu.GetNext());
        //    return GetSystemProperty(pair.Key, pair.Value);
        //}

        //public static KeyValuePair<System.Type, PropertyInfo> ParsePropertyName(string propertyString)
        //{
        //    string[] strings = propertyString.Split(',');
        //    if (string.IsNullOrEmpty(strings[strings.Length - 1]))
        //    {
        //        Array.Resize(ref strings, strings.Length - 1);
        //    }

        //    string parentTypeName = Serializer.UnMakeHex(strings[0]);
        //    string propertyName = Serializer.UnMakeHex(strings[1]);
        //    System.Type parentType = Serializer.ParseTypeNameS(parentTypeName);

        //    if (strings.Length < 2)
        //    {
        //        throw new InvalidOperationException("invalid number of parameters");
        //    }
        //    //else if (strings.Length == 2)
        //    //{
        //    //    return new KeyValuePair<System.Type, PropertyInfo>(parentType, parentType.GetProperty(propertyName));
        //    //}

        //    System.Type[] parameterTypes = new System.Type[strings.Length - 2];

        //    int i;
        //    for (i = 2; i < strings.Length; i++)
        //    {
        //        string parameterTypeName = Serializer.UnMakeHex(strings[i]);
        //        parameterTypes[i - 2] = Serializer.ParseTypeNameS(parameterTypeName);
        //    }

        //    return new KeyValuePair<System.Type, PropertyInfo>(parentType, parentType.GetProperty(propertyName, parameterTypes));
        //}

        //public override void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(FormatPropertyName((ParentType as ISystemType).InternalType, InternalProperty));
        //}

        //public string FormatPropertyName(System.Type parentType, PropertyInfo propertyInfo)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, ProjectElement.DecideAssemblyVersion)));
        //    sb.Append(",");
        //    sb.Append(Serializer.MakeHex(propertyInfo.Name));
        //    sb.Append(",");
        //    foreach (ParameterInfo pi in propertyInfo.GetIndexParameters())
        //    {
        //        sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType, ProjectElement.DecideAssemblyVersion)));
        //        sb.Append(",");
        //    }
        //    return sb.ToString();

        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        private static Dictionary<PropertyInfo, SystemProperty> _systemProperties = new Dictionary<PropertyInfo, SystemProperty>();
        protected static Dictionary<PropertyInfo, SystemProperty> SystemProperties
        {
            get { return _systemProperties; }
        }

        protected SystemProperty(PropertyInfo internalProperty)
        {
            if (internalProperty == null) { throw new ArgumentNullException("internalProperty"); }

            //base.ParentType = SystemType.GetSystemType2(parentType);
            base.PropertyType = SystemType.GetSystemType(internalProperty.PropertyType);

            _internalProperty = internalProperty;

            MethodInfo[] accessors = _internalProperty.GetAccessors(true);
        }

        public override ProjectElement BeginClone()
        {
            return new Property();
        }
        //public override ProjectElement Clone()
        //{
        //    throw new NotImplementedException();
        //}

        public PropertyInfo InternalProperty
        {
            get
            {
                return _internalProperty;
            }
        }

        public override string Name
        {
            get
            {
                return InternalProperty.Name;
            }
        }


        public override Type PropertyType
        {
            get
            {
                //if (base.PropertyType == null)
                //{
                //    base.PropertyType = SystemType.GetSystemType2(InternalProperty.PropertyType);
                //}

                return base.PropertyType;
            }
            set
            {
            }
        }

        public override MemberAccessibility Accessibility
        {
            get
            {
                //return MemberAccessibility.Public;
                //return InternalProperty.Accessibility;
                return base.Accessibility;
            }
            set
            {
            }
        }

        private PropertyInfo _internalProperty;

        //#region ICustomSerialization Members

        //public void Deserialize(IEnumerable<string> lines)
        //{
        //}

        //public IEnumerable<string> Serialize()
        //{
        //    return new string[] { FormatPropertyName((ParentType as ISystemType).InternalType, InternalProperty) };
        //}

        //#endregion
    }
}
