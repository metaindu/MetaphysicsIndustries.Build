using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class SelectTypeMenuItemSource : TypeMenuItemSource
    {
        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
        {
            List<MenuItem> items = new List<MenuItem>();

            items.Add(new SelectTypeMenuItem(connectionManager));
            items.Add(new SeparatorMenuItem());

            items.AddRange(base.GetMenuItems(connectionManager));

            return items.ToArray();
        }
    }
}
