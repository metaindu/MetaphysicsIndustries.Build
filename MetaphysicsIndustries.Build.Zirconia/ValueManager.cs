using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ValueManager<T, TDummy> : IValueManager<T>
    {
        public ValueManager(IValueContainer<T, TDummy> valueContainer)
        {
            _valueContainer = valueContainer;
        }
        IValueContainer<T, TDummy> _valueContainer;

        #region IValueManager<T> Members

        public void ApplyValue(T value)
        {
            _valueContainer.Value = value;
        }
        public T GetValue()
        {
            return _valueContainer.Value;
        }

        #endregion
    }
}
