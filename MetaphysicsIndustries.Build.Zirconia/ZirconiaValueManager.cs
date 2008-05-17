using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ZirconiaValueManager<T> : IValueManager<ZirconiaElement<T>>
        where T : ProjectElement
    {
        public ZirconiaValueManager(IValueManager<T> valueManager)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _valueManager = valueManager;
        }
        IValueManager<T> _valueManager;
        ZirconiaElement<T> _value = null;

        #region IValueManager<ZirconiaElement<T>> Members

        public void ApplyValue(ZirconiaElement<T> value)
        {
            _value = value;
            if (value != null)
            {
                _valueManager.ApplyValue(value.ProjectElement);
            }
        }
        public ZirconiaElement<T> GetValue()
        {
            return _value;
        }

        #endregion
    }
}
