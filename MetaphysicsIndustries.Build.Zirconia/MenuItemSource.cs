using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class MenuItemSource<T>
        where T : ProjectElement 
    {
        //public MenuItemSource(IValueManager<T> valueManager)
        //{
        //    if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

        //    _valueManager = valueManager;
        //}

        //private IValueManager<T> _valueManager;
        //public IValueManager<T> ValueManager
        //{
        //    get { return _valueManager; }
        //}

        public abstract MenuItem[] GetMenuItems(IConnectionManager connectionManager);
            //IValueManager<T> valueManager);
    }
}
