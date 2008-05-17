using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class SingleMenuItemSource<TValue, TItem, TInfo> : MenuItemSource<TValue>
        where TValue : ProjectElement
        where TItem : TValue
        where TInfo : InfoManager<TItem>, new()
    {
        public SingleMenuItemSource(string text)
        {
            _text = text;
        }

        private string _text;

        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
            //IValueManager<TValue> valueManager)
        {
            return new MenuItem[1] { new ElementMenuItem<TValue, TItem, TInfo>(_text, connectionManager) };
        }
    }
}
