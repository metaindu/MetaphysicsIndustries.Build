using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class InterlinkingMenuItemSource : MenuItemSource<Interlinking>
    {
        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
            //IValueManager<Interlinking> valueManager)
        {
            return new MenuItem[1] { new ElementMenuItem<Interlinking, Interlinking, InterlinkingInfoManager>("Interlinking", connectionManager) };
        }
    }
}
