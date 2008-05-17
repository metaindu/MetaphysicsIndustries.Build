using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    //public class ZirconiaSubElement<T> : ZirconiaSubElement<T, ZirconiaElement<T>>
    //    where T : ProjectElement
    //{
    //    public ZirconiaSubElement(string name, IValueManager<T> valueManager)
    //        : base(name, valueManager)
    //    {
    //    }
    //}

    public class ZirconiaSubElement<T> : SubElement<T>, IZirconiaSubElement, IMenuManager
        where T : ProjectElement//, new()
    {
        public ZirconiaSubElement(string name, IValueManager<T> valueManager, MenuItemSource<T> menuItemSource)//, InfoManagerBase infoManager)
            : base(name, valueManager)
        {
            //if (menuItemSource == null) { throw new ArgumentNullException("menuItemSource"); }

            _menuItemSource = menuItemSource;

            _path = new ZirconiaPath(this);
            //Path.To = item;
            //ParentSubElementBaseContainer = ParentSubElementBaseContainer; //connect path as appropriate


            //_infoManager = infoManager;

            _elementValueManager = new ZirconiaValueManager<T>(valueManager);
        }

        public override void Dispose()
        {
            if (ParentSubElementBaseContainer != null)
            {
                ParentSubElementBaseContainer.SubElements.Remove(this);
            }

            SetElement(null, null);

            if (Path.ParentCrystallineControl != null)
            {
                Path.ParentCrystallineControl.RemovePath(Path);
            }

            Path.Dispose();

            base.Dispose();
        }

        //InfoManagerBase _infoManager;

        ZirconiaValueManager<T> _elementValueManager;



        public bool IsConnectableElement(ZirconiaElementBase candidate)
        {
            if (candidate == null)
            {
                return true;
            }

            return (candidate.ProjectElementBase is T);
        }

        //public void ConnectElement<U>(ZirconiaElementBase element)
        //    where U : ProjectElement
        //{
        //    if (!(element is ZirconiaElement<U>)) { throw new ArgumentException("element"); }
            
        //    //SetElement((ZirconiaElement<U>)element);
        //}

        public void ConnectNullElement()
        {
            ConnectElement(null);
        }

        //public void ConnectElement<U>(ZirconiaElement<U> element)
        //    where U : T
        //{
        //    if (element == null)
        //    {
        //        ConnectElement(null, null);
        //    }
        //    else
        //    {
        //        ConnectElement(element, element.ProjectElement);
        //    }
        //}

        public void ConnectElement(ZirconiaElementBase element)
        {
            //if (element == null ) { throw new ArgumentNullException("element"); }

            if (IsConnectableElement(element))
            {
                if (element == null)
                {
                    SetElement(null, null);
                }
                else
                {
                    SetElement(element, (T)element.ProjectElementBase);
                }
            }
        }

        protected void SetElement(ZirconiaElementBase element, T value)
        {
            if (_element != element)
            {
                if (_element != null && value == null &&
                    ParentSubElementBaseContainer is ElementSectionBase &&
                    ValueManager is ICollectionValueManager<T>)
                {
                    ((ICollectionValueManager<T>)ValueManager).RemoveValue((T)_element.ProjectElementBase);
                }

                if (_element != null)
                {
                    //because it already has an element, we know that this ZSE's parent is a ZE, rather than a section.
                    //ZSEs within sections only ever get assigned a ZE once, and then they're thrown away.
                    _element.Connectors.Remove(this);
                    if (Path != null)
                    {
                        Path.To = null;
                    }
                }

                _element = element;
                Item = value;

                if (_element != null)
                {
                    _element.Connectors.Add(this);
                    if (Path != null)
                    {
                        Path.To = element;
                    }
                }

                if (_element == null && 
                    ParentSubElementBaseContainer != null &&
                    ParentSubElementBaseContainer is ElementSectionBase)
                {
                    ParentSubElementBaseContainer.SubElements.Remove(this);
                    Dispose();
                }
            }
        }

        private ZirconiaElementBase _element;
        public ZirconiaElementBase Element
        {
            get { return _element; }
            //set
            //{
            //    if (_element != value)
            //    {
            //        if (_element != null)
            //        {
            //            _element.Connectors.Remove(this);
            //            if (Path != null)
            //            {
            //                Path.To = null;
            //            }
            //        }

            //        _element = value;
            //        Item = _element.ProjectElement;

            //        if (_element != null)
            //        {
            //            _element.Connectors.Add(this);
            //            if (Path != null)
            //            {
            //                Path.To = value;
            //            }
            //        }
            //    }
            //}
        }


        //public override ZirconiaElement<T> Item
        //{
        //    //get
        //    //{
        //    //    return _parentZirconiaElement;
        //    //}
        //    set
        //    {
        //        if (Item != value)
        //        {
        //            if (Item != null)
        //            {
        //                Item.Connectors.Remove(this);
        //                if (Path != null)
        //                {
        //                    Path.To = null;
        //                }
        //            }

        //            SetItem(value);

        //            if (Item != null)
        //            {
        //                Item.Connectors.Add(this);
        //                if (Path != null)
        //                {
        //                    Path.To = value;
        //                }
        //            }
        //        }
        //    }
        //}

        private ZirconiaPath _path;
        public ZirconiaPath Path
        {
            get { return _path; }
        }

        public override ISubElementBaseContainer ParentSubElementBaseContainer
        {
            set
            {
                if (value == null)
                {
                    Path.From = null;
                    Path.State = ZirconiaPathState.Owner;
                    Path.ParentCrystallineControl = null;
                }
                else
                {
                    if (value.ContainingElement != null &&
                        value.ContainingElement.Framework != null)
                    {
                        Path.ParentCrystallineControl = value.ContainingElement.Framework.ParentControl;
                    }
                    else
                    {
                        Path.ParentCrystallineControl = null;
                    }

                    Path.From = value.ContainingElement;

                    if (value is ZirconiaElementBase)
                    {
                        Path.State = ZirconiaPathState.Using;
                    }
                    else
                    {
                        Path.State = ZirconiaPathState.Owner;
                    }

                    RoutePath();
                }

                base.ParentSubElementBaseContainer = value;
            }
        }

        public void RoutePath()
        {
            if (Path.ParentCrystallineControl != null)
            {
                Path.ParentCrystallineControl.RoutePath(Path);
            }
        }

        protected override void RenderValue(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width, SizeF size)
        {
        }

        public ZirconiaElementBase ContainingElement
        {
            get { return ParentSubElementBaseContainer.ContainingElement; }
        }

        public PointF GetNewElementLocation()
        {
            PointF location = GetPosition();
            location.X += ContainingElement.Width + 31;
            location.Y -= 1;
            return location;
        }



        private MenuItemSource<T> _menuItemSource;
        //private MenuItemSource<ZirconiaElement<T>> _menuItemSource;

        public override bool ExisingItemEnabled
        {
            get { return true; }
        }
        public override string ExistingItemText
        {
            get { return "Use Existing"; }
        }
        public override MenuItem[] GetMenuItems()
        {
            return _menuItemSource.GetMenuItems(
                //ValueManager);
                this);
        }
        public override bool HasMenuItems
        {
            get { return true; }
        }
        public override bool RemoveItemEnabled
        {
            get { return Item != null; }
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
