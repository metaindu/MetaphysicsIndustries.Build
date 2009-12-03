using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    //[CustomInstantiationAttribute("CreateSystemFieldForDeserialization")]
    public class SystemField : Field//, ICustomSerialization
    {
        public static SystemField GetSystemField(System.Type parentType, FieldInfo field)
        {
            if (SystemFields.ContainsKey(field))
            {
                return SystemFields[field];
            }

            SystemField newField = new SystemField(parentType, field);
            SystemFields[field] = newField;
            //newField.ParentType = SystemType.GetSystemType2(parentType);
            return newField;
        }

        //public static SystemField CreateSystemFieldForDeserialization(Deserializer des, IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    KeyValuePair<System.Type, FieldInfo> pair = ParseFieldName(enu.GetNext());
        //    return GetSystemField(pair.Key, pair.Value);
        //}

        //public static KeyValuePair<System.Type, FieldInfo> ParseFieldName(string propertyString)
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
        //    //    return new KeyValuePair<System.Type, FieldInfo>(parentType, parentType.GetField(propertyName));
        //    //}

        //    System.Type[] parameterTypes = new System.Type[strings.Length - 2];

        //    int i;
        //    for (i = 2; i < strings.Length; i++)
        //    {
        //        string parameterTypeName = Serializer.UnMakeHex(strings[i]);
        //        parameterTypes[i - 2] = Serializer.ParseTypeNameS(parameterTypeName);
        //    }

        //    return new KeyValuePair<System.Type, FieldInfo>(parentType, parentType.GetField(propertyName));
        //}

        //public override void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(FormatFieldName((ParentType as ISystemType).InternalType, InternalField));
        //}

        //public string FormatFieldName(System.Type parentType, FieldInfo propertyInfo)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, ProjectElement.DecideAssemblyVersion)));
        //    sb.Append(",");
        //    sb.Append(Serializer.MakeHex(propertyInfo.Name));
        //    //sb.Append(",");
        //    //foreach (ParameterInfo pi in propertyInfo.GetIndexParameters())
        //    //{
        //    //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType)));
        //    //    sb.Append(",");
        //    //}
        //    return sb.ToString();

        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        private static Dictionary<FieldInfo, SystemField> _systemFields = new Dictionary<FieldInfo, SystemField>();
        protected static Dictionary<FieldInfo, SystemField> SystemFields
        {
            get { return _systemFields; }
        }

        protected SystemField(System.Type parentType, FieldInfo internalField)
        {
            if (internalField == null) { throw new ArgumentNullException("internalField"); }

            base.ParentType = SystemType.GetSystemType(parentType);
            base.FieldType = SystemType.GetSystemType(internalField.FieldType);

            _internalField = internalField;

            base.Name = internalField.Name;

            FieldAttributes fa = _internalField.Attributes;
            FieldAttributes access = (fa & FieldAttributes.FieldAccessMask);

            if (access == FieldAttributes.Assembly)
            {
                base.Accessibility = MemberAccessibility.Internal;
            }
            if (access == FieldAttributes.Public)
            {
                base.Accessibility = MemberAccessibility.Public;
            }
            if (access == FieldAttributes.Private)
            {
                base.Accessibility = MemberAccessibility.Private;
            }
            if (access == FieldAttributes.FamANDAssem)
            {
                base.Accessibility = MemberAccessibility.ProtectedPrivate;
            }
            if (access == FieldAttributes.FamORAssem)
            {
                base.Accessibility = MemberAccessibility.PublicProtected;
            }
            if (access == FieldAttributes.Family)
            {
                base.Accessibility = MemberAccessibility.Protected;
            }

            base.IsStatic = ((fa & FieldAttributes.Static) == FieldAttributes.Static);
            base.IsInitOnly = ((fa & FieldAttributes.InitOnly) == FieldAttributes.InitOnly);
            base.IsLiteral = ((fa & FieldAttributes.Literal) == FieldAttributes.Literal);
        }

        public override ProjectElement BeginClone()
        {
            return new Field();
        }
        //public override ProjectElement Clone()
        //{
        //    throw new NotImplementedException();
        //}

        public override MemberAccessibility Accessibility
        {
            get { return base.Accessibility; }
            set { }
        }
        public override bool IsInitOnly
        {
            get { return base.IsInitOnly; }
            set { }
        }
        public override bool IsLiteral
        {
            get { return base.IsLiteral; }
            set { }
        }

        public FieldInfo InternalField
        {
            get { return _internalField; }
        }

        public override string Name
        {
            get { return base.Name; }
        }

        public override Type FieldType
        {
            get { return base.FieldType; }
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

        private FieldInfo _internalField;

        //#region ICustomSerialization Members

        //public void Deserialize(IEnumerable<string> lines)
        //{
        //}

        //public IEnumerable<string> Serialize()
        //{
        //    return new string[] { FormatFieldName((ParentType as ISystemType).InternalType, InternalField) };
        //}

        //#endregion
    }
}
