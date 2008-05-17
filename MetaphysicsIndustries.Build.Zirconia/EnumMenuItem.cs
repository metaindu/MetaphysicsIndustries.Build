using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EnumMenuItem<T> : MenuItem
    {
        public EnumMenuItem(T value, IValueManager<T> valueManager)
        {
            if (!(typeof(T)).IsEnum) { throw new InvalidOperationException("The type parameter given to EnumSubElement<T> is not an enum."); }
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _value = value;
            _text = Enum.GetName(typeof(T), value);
            _valueManager = valueManager;
        }

        public override void Click(ZirconiaControl control)
        {
            _valueManager.ApplyValue(_value);
        }

        IValueManager<T> _valueManager;
        private T _value;
        private string _text;
        public override string Text
        {
            get { return _text; }
        }
    }
}
