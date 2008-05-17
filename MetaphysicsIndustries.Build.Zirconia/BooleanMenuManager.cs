using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    //public class BooleanMenuManager : MenuManager
    //{
    //    public BooleanMenuManager(IValueManager<bool> valueManager)
    //    {
    //        if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

    //        _valueManager = valueManager;
    //    }

    //    IValueManager<bool> _valueManager;

    //    public override MenuItem[] GetMenuItems()
    //    {
    //        MenuItem[] items = new MenuItem[2];
    //        items[0] = new BooleanMenuItem(true, _valueManager);
    //        items[1] = new BooleanMenuItem(false, _valueManager);

    //        items[_valueManager.GetValue() ? 0 : 1].IsChecked = true;

    //        return items;
    //    }

    //    public override string ValueItemText
    //    {
    //        get { return "Set Value"; }
    //    }

    //    public override bool HasMenuItems
    //    {
    //        get { return true; }
    //    }
    //}
}
