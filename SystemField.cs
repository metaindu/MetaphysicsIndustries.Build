using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;

namespace MetaphysicsIndustries.Build
{
    [SerializationCreatorMethodAttribute("CreateSystemFieldForDeserialization")]
    public class SystemField : Field
    {
        public static SystemField GetSystemField(System.Type parentType, FieldInfo property)
        {
            if (SystemFields.ContainsKey(property))
            {
                return SystemFields[property];
            }

            SystemField newField = new SystemField(property);
            SystemFields[property] = newField;
            newField.ParentType = SystemType.GetSystemType(parentType);
            return newField;
        }

        public static ISerializable CreateSystemFieldForDeserialization(IEnumerable<string> lines)
        {
            StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
            KeyValuePair<System.Type, FieldInfo> pair = ParseFieldName(enu.GetNext());
            return GetSystemField(pair.Key, pair.Value);
        }

        public static KeyValuePair<System.Type, FieldInfo> ParseFieldName(string propertyString)
        {
            string[] strings = propertyString.Split(',');
            if (string.IsNullOrEmpty(strings[strings.Length - 1]))
            {
                Array.Resize(ref strings, strings.Length - 1);
            }

            string parentTypeName = Serializer.UnMakeHex(strings[0]);
            string propertyName = Serializer.UnMakeHex(strings[1]);
            System.Type parentType = Serializer.ParseTypeName(parentTypeName);

            if (strings.Length < 2)
            {
                throw new InvalidOperationException("invalid number of parameters");
            }
            //else if (strings.Length == 2)
            //{
            //    return new KeyValuePair<System.Type, FieldInfo>(parentType, parentType.GetField(propertyName));
            //}

            System.Type[] parameterTypes = new System.Type[strings.Length - 2];

            int i;
            for (i = 2; i < strings.Length; i++)
            {
                string parameterTypeName = Serializer.UnMakeHex(strings[i]);
                parameterTypes[i - 2] = Serializer.ParseTypeName(parameterTypeName);
            }

            return new KeyValuePair<System.Type, FieldInfo>(parentType, parentType.GetField(propertyName));
        }

        public override void Serialize(SerializationContext ser)
        {
            ser.WriteLine(FormatFieldName((ParentType as SystemType).InternalType, InternalField));
        }

        public string FormatFieldName(System.Type parentType, FieldInfo propertyInfo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, true)));
            sb.Append(",");
            sb.Append(Serializer.MakeHex(propertyInfo.Name));
            //sb.Append(",");
            //foreach (ParameterInfo pi in propertyInfo.GetIndexParameters())
            //{
            //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType)));
            //    sb.Append(",");
            //}
            return sb.ToString();

        }

        public override void Deserialize(DeserializationContext des)
        {
        }

        private static Dictionary<FieldInfo, SystemField> _systemFields = new Dictionary<FieldInfo, SystemField>();
        protected static Dictionary<FieldInfo, SystemField> SystemFields
        {
            get { return _systemFields; }
        }

        protected SystemField(FieldInfo internalField)
        {
            if (internalField == null) { throw new ArgumentNullException("internalField"); }

            base.FieldType = null;

            _internalField = internalField;
        }

        public FieldInfo InternalField
        {
            get
            {
                return _internalField;
            }
        }

        public override string Name
        {
            get
            {
                return InternalField.Name;
            }
        }


        public override Type FieldType
        {
            get
            {
                if (base.FieldType == null)
                {
                    base.FieldType = SystemType.GetSystemType(InternalField.FieldType);
                }

                return base.FieldType;
            }
            set
            {
            }
        }

        private FieldInfo _internalField;
    }
}
