using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class MenuManager : IMenuManager
    {
        //public MenuManager(ZirconiaControl control)
        //{
        //}

        //public abstract string ContentClassName { get; }


        public virtual string ValueItemText
        {
            get { return "Set Value"; }
        }
        public virtual string ExistingItemText
        {
            get { return "Use Existing"; }
        }
        public virtual string RemoveItemText
        {
            get { return "Remove"; }
        }
        public virtual bool ExisingItemEnabled
        {
            get { return false; }
        }
        public virtual bool RemoveItemEnabled
        {
            get { return false; }
        }
        public virtual bool HasMenuItems
        {
            get { return false; }
        }
        public virtual MenuItem[] GetMenuItems()
        {
            return new MenuItem[0];
        }
        public virtual void DefaultClick(object sender, EventArgs e, ZirconiaControl control)
        {
        }
    }
}
