using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class TypeMenuItemSource : MenuItemSource<Type>
    {
        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
            //IValueManager<Type> valueManager)
        {
            List<MenuItem> items = new List<MenuItem>();

            items.Add(new ElementMenuItem<Type, Class, ClassInfoManager>("Class", connectionManager));
            items.Add(new ElementMenuItem<Type, Interface, InterfaceInfoManager>("Interface", connectionManager));
            items.Add(new ElementMenuItem<Type, ValueType, ValueTypeInfoManager>("Value Type", connectionManager));
            items.Add(new ElementMenuItem<Type, EnumType, EnumTypeInfoManager>("Enum Type", connectionManager));
            //items.Add(new ElementMenuItem<Type,,>("Delegate", valueManager));

            return items.ToArray();
        }
    }
}
