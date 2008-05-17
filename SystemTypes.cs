using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public abstract class SystemTypes
    {
        private static Type _void = SystemType.GetSystemType(typeof(void));
        public static Type Void { get { return _void; } }

        private static Class _object = (Class)SystemType.GetSystemType(typeof(object));
        public static Class Object { get { return _object; } }

        private static Type _string = SystemType.GetSystemType(typeof(string));
        public static Type String { get { return _string; } }

        private static Type _boolean = SystemType.GetSystemType(typeof(bool));
        public static Type Boolean
        {
            get { return _boolean; }
        }
        private static Type _int32 = SystemType.GetSystemType(typeof(int));
        public static Type Int32
        {
            get { return _int32; }
        }
        private static Type _single = SystemType.GetSystemType(typeof(float));
        public static Type Single
        {
            get { return _single; }
        }
        private static Type _double = SystemType.GetSystemType(typeof(double));
        public static Type Double
        {
            get { return _double; }
        }
        private static Class _valueType = (Class)SystemType.GetSystemType(typeof(System.ValueType));
        public static Class ValueType
        {
            get { return _valueType; }
        }
        private static Class _enumType = (Class)SystemType.GetSystemType(typeof(System.Enum));
        public static Class EnumType
        {
            get { return _enumType; }
        }
    }
}
