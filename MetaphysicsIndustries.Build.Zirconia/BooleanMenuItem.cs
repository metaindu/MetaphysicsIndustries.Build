using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BooleanMenuItem : MenuItem
    {
        public BooleanMenuItem(bool value, IValueManager<bool> valueManager)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _value = value;
            _text = value.ToString();
            _valueManager = valueManager;
        }

        public override void Click(ZirconiaControl control)
        {
            _valueManager.ApplyValue(_value);
        }

        private IValueManager<bool> _valueManager;
        private bool _value;
        private string _text;
        public override string Text
        {
            get { return _text; }
        }
    }
}
