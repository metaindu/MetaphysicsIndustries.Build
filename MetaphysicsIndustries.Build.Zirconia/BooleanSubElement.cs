using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BooleanSubElement : SubElement<bool>
    {
        public BooleanSubElement(string name, IValueManager<bool> valueManager)
            : base(name, valueManager)
        {

        }


        public override MenuItem[] GetMenuItems()
        {
            MenuItem[] items = new MenuItem[2];
            items[0] = new BooleanMenuItem(true, ValueManager);
            items[1] = new BooleanMenuItem(false, ValueManager);

            items[ValueManager.GetValue() ? 0 : 1].IsChecked = true;

            return items;
        }
        public override string ValueItemText
        {
            get { return "Set Value"; }
        }
        public override bool HasMenuItems
        {
            get { return true; }
        }
    }
}
