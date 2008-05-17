using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EnumMenuManager<T> : MenuManager
    {
        public EnumMenuManager(IValueManager<T> valueManager)
        {
            if (!(typeof(T)).IsEnum) { throw new InvalidOperationException("The type parameter given to EnumSubElement<T> is not an enum."); }
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _valueManager = valueManager;
        }

        private IValueManager<T> _valueManager;

        public override MenuItem[] GetMenuItems()
        {
            T[] values = (T[])(Enum.GetValues(typeof(T)));
            List<MenuItem> items = new List<MenuItem>(values.Length);

            T currentValue = _valueManager.GetValue();

            foreach (T value in values)
            {
                MenuItem item = new EnumMenuItem<T>(value, _valueManager);
                items.Add(item);
                if (currentValue.Equals(value))
                {
                    item.IsChecked = true;
                }
            }

            return items.ToArray();
        }

        public override bool HasMenuItems
        {
            get
            {
                return true;
            }
        }
    }
}
