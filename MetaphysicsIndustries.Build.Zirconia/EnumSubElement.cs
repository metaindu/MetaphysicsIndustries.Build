using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EnumSubElement<T> : SubElement<T>
    {
        public EnumSubElement(string name, IValueManager<T> valueManager)
            : base(name, valueManager)
        {
            if (!(typeof(T)).IsEnum) { throw new InvalidOperationException("The type parameter given to EnumSubElement<T> is not an enum."); }
        }


        public override MenuItem[] GetMenuItems()
        {
            T[] values = (T[])(Enum.GetValues(typeof(T)));
            List<MenuItem> items = new List<MenuItem>(values.Length);

            T currentValue = ValueManager.GetValue();

            foreach (T value in values)
            {
                MenuItem item = new EnumMenuItem<T>(value, ValueManager);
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
