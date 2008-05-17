using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IMenuManager
    {
        string ValueItemText { get; }
        string ExistingItemText { get; }
        string RemoveItemText { get; }
        bool ExisingItemEnabled { get; }
        bool RemoveItemEnabled { get; }
        bool HasMenuItems { get; }
        MenuItem[] GetMenuItems();
        void DefaultClick(object sender, EventArgs e, ZirconiaControl control);
    }
}
