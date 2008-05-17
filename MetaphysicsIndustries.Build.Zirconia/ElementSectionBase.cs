using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class ElementSectionBase : ISubElementBaseContainer, IConnectionManager, IDisposable, IMenuManager
    {
        public static float HeaderHeight
        {
            get { return 16; }
        }
        public static float SubElementHeight
        {
            get { return 14; }
        }
        public static float SubElementIndent
        {
            get { return 8; }
        }

        public ElementSectionBase()
        {
            _subElements = new ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection(this);
            _name = CSharpRenderer.Pluralize(ContentClassName);

            UpdateSizeForMembers();
        }

        public virtual void Dispose()
        {
            DisposeSubElements();

            ParentZirconiaElementBase = null;
        }

        private void DisposeSubElements()
        {
            SubElementBase[] array = new SubElementBase[_subElements.Count];
            
            _subElements.CopyTo(array, 0);
            foreach (SubElementBase sub in array)
            {
                if (sub is IZirconiaSubElement)
                {
                    ((IZirconiaSubElement)sub).ConnectNullElement();
                }
            }

            _subElements.Clear();

            foreach (SubElementBase sub in array)
            {
                sub.Dispose();
            }

            _subElements.Dispose();
        }

        private ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection _subElements;
        public ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection SubElements
        {
            get { return _subElements; }
        }

        float _headerWidth;
        protected float HeaderWidth
        {
            get { return _headerWidth; }
            set
            {
                if (_headerWidth != value)
                {
                    _headerWidth = value;

                    UpdateSizeForMembers();
                }
            }
        }

        public void UpdateSizeForMembers()
        {
            float height = HeaderHeight + 2;
            float width = HeaderWidth;
            SizeF size;

            foreach (SubElementBase sub in SubElements)
            {
                size = sub.Size;
                height += size.Height;
                width = Math.Max(width, SubElementIndent + size.Width);
            }

            Size = new SizeF(width, height);
        }

        public SubElementBase GetSubElementFromPointInDocumentSpace(PointF subElementBaseContainerLocation, PointF locationInDocSpace)
        {
            SizeF size = new SizeF(ParentZirconiaElementBase.Width, Height);
            RectangleF rect = new RectangleF(subElementBaseContainerLocation, size);
            if (!rect.Contains(locationInDocSpace))
            {
                return null;
            }

            float top = HeaderHeight + subElementBaseContainerLocation.Y;

            if (top > locationInDocSpace.Y)
            {
                return null;
            }

            foreach (SubElementBase sub in SubElements)
            {
                top += sub.Height;

                if (locationInDocSpace.Y < top)
                {
                    return sub;
                }
            }

            return null;
        }




        private ZirconiaElementBase _parentZirconiaElementBase;
        public ZirconiaElementBase ParentZirconiaElementBase
        {
            get { return _parentZirconiaElementBase; }
            set
            {
                if (_parentZirconiaElementBase != value)
                {
                    if (_parentZirconiaElementBase != null)
                    {
                        _parentZirconiaElementBase.Sections.Remove(this);
                    }

                    _parentZirconiaElementBase = value;

                    if (_parentZirconiaElementBase != null)
                    {
                        _parentZirconiaElementBase.Sections.Add(this);
                    }
                }
            }
        }

        public virtual void Render(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width)
        {
            g.DrawLine(pen, left, top + HeaderHeight, left + width, top + HeaderHeight);

            RenderHeader(g, pen, brush, font, left, top, width);
            RenderSubElements(g, pen, brush, font, left, top, width);
        }

        protected virtual void RenderHeader(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width)
        {
            g.DrawString(Name, font, brush, left, top);
            HeaderWidth = g.MeasureString(Name, font).Width;
        }

        protected virtual void RenderSubElements(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width)
        {
            float y = top + HeaderHeight;

            foreach (SubElementBase subElement in SubElements)
            {
                subElement.Render(g, pen, brush, font, left + SubElementIndent, y, width - SubElementIndent);
                y += subElement.Height;
            }
        }

        private SizeF _size;
        public SizeF Size
        {
            get { return _size; }
            set
            {
                if (_size != value)
                {
                    _size = value;

                    if (ParentZirconiaElementBase != null)
                    {
                        ParentZirconiaElementBase.UpdateSizeForMembers();
                    }
                }
            }
        }
        public float Width
        {
            get { return Size.Width; }
        }
        public float Height
        {
            get { return Size.Height; }
        }

        private string _name;
        public string Name
        {
            get
            {
                return _name;
            }
        }

        private InfoManagerBase _infoManager;

        public InfoManagerBase InfoManager
        {
            get { return _infoManager; }
            set { _infoManager = value; }
        }


        //List<string> _contentClassNames = new List<string>();
        //public IList<string> ContentClassNames
        //{
        //    get { return _contentClassNames; }
        //}

        ////List<SectionItemAdderBase> _itemAdders = new List<SectionItemAdderBase>();
        //public abstract IList<SectionItemAdderBase> ItemAdders
        //{
        //    get;// { return _itemAdders; }
        //}
        //public abstract SectionItemAdderBase SingleItemAdder
        //{
        //    get;
        //}

        public virtual PointF GetPosition()
        {
            return ParentZirconiaElementBase.GetElementSectionPosition(this);
        }

        public ZirconiaElementBase ContainingElement
        {
            get { return ParentZirconiaElementBase; }
        }

        public PointF GetSubElementPositionInDocumentSpace(SubElementBase subElement)
        {
            PointF pt = GetPosition();

            pt.Y += SubElements.IndexOf(subElement) * SubElementHeight + HeaderHeight;

            return pt;
        }

        public void RoutePaths()
        {
            foreach (SubElementBase sub in SubElements)
            {
                if (sub is IZirconiaSubElement)
                {
                    ((IZirconiaSubElement)sub).RoutePath();
                }
            }
        }

        public abstract bool IsConnectableElement(ZirconiaElementBase candidate);
        public abstract void ConnectElement(ZirconiaElementBase candidate);

        public PointF GetNewElementLocation()
        {
            PointF location = GetPosition();
            location.X += ParentZirconiaElementBase.Width + 31;
            location.Y += ElementSectionBase.HeaderHeight + SubElements.Count * ElementSectionBase.SubElementHeight - 1;
            return location;
        }

        public void RenameSubElements()
        {
            int i;

            for (i = 0; i < SubElements.Count; i++)
            {
                SubElements[i].Name = i.ToString();
            }

            UpdateSizeForMembers();
        }




        public abstract string ContentClassName { get; }





        #region IMenuManager Members

        public string ValueItemText
        {
            get { return "Add New"; }
        }
        public string ExistingItemText
        {
            get { return "Add Existing"; }
        }
        public string RemoveItemText
        {
            get { return "Remove"; }
        }
        public bool ExisingItemEnabled
        {
            get { return true; }
        }
        public bool RemoveItemEnabled
        {
            get { return true; }
        }
        public bool HasMenuItems
        {
            get { return true; }
        }
        public abstract MenuItem[] GetMenuItems();
        public void DefaultClick(object sender, EventArgs e, ZirconiaControl control)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion

    }
}
