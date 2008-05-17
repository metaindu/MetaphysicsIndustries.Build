using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class ElementSection<TChild> : ElementSectionBase
        //where TParent : ProjectElement//, new()
        where TChild : ProjectElement//, new()
    {
        public ElementSection(ICollectionValueManager<TChild> valueManager, MenuItemSource<TChild> menuItemSource)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }
            if (menuItemSource == null) { throw new ArgumentNullException("menuItemSource"); }

            _valueManager = valueManager;
            _menuItemSource = menuItemSource;

        }
        private ICollectionValueManager<TChild> _valueManager;
        protected ICollectionValueManager<TChild> ValueManager
        {
            get { return _valueManager; }
        }

        public override bool IsConnectableElement(ZirconiaElementBase candidate)
        {
            if (candidate == null)
            {
                return false;
            }

            if (candidate == ParentZirconiaElementBase)
            {
                return false;
            }

            return (candidate.ProjectElementBase is TChild);
        }

        public override void ConnectElement(ZirconiaElementBase candidate)
        {
            if (candidate == null) { throw new ArgumentNullException("candidate"); }

            if (IsConnectableElement(candidate))
            {
                //add a ZSE<TChild> and connect to that
                ZirconiaSubElement<TChild> sub = new ZirconiaSubElement<TChild>(SubElements.Count.ToString(), ValueManager, null);
                SubElements.Add(sub);
                sub.ConnectElement(candidate);
            }
        }

        MenuItemSource<TChild> _menuItemSource;

        #region IMenuManager Members

        public override MenuItem[] GetMenuItems()
        {
            return _menuItemSource.GetMenuItems(this);
        }

        #endregion
    }
}
