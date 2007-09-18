using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Plugin
{
    class TypeConverter : System.ComponentModel.TypeConverter
    {
        public override bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                return true;
            }

            return base.CanConvertTo(context, destinationType);
        }

        public override object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType)
        {
            if (!(value is MetaphysicsIndustries.Build.Plugin.Type)) { throw new ArgumentException("\"value\" is not of the correct type"); }

            if (destinationType == typeof(string))
            {
                return ((MetaphysicsIndustries.Build.Plugin.Type)(value)).NameForDeclaration;
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
