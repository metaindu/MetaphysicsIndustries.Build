using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ElementMenuManager<T> : MenuManager
        where T : ProjectElement
    {
        public ElementMenuManager(MenuItemSource menuItemSource, IValueManager<T> valueManager)
        {
            if (menuItemSource == null) { throw new ArgumentNullException("menuItemSource"); }
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _menuItemSource = menuItemSource;
            _valueManager = valueManager;
        }

        private IValueManager<T> _valueManager;
        private MenuItemSource _menuItemSource;

        public override bool ExisingItemEnabled
        {
            get { return true; }
        }
        public override string ExistingItemText
        {
            get { return "Add Existing"; }
        }
        public override MenuItem[] GetMenuItems()
        {
            return _menuItemSource.GetMenuItems();
        }
        public override bool HasMenuItems
        {
            get { return true; }
        }
        public override bool RemoveItemEnabled
        {
            get { return true; }
        }
        public override string RemoveItemText
        {
            get { return "Disconnect"; }
        }
        public override string ValueItemText
        {
            get { return "Create New"; }
        }
    }
}
