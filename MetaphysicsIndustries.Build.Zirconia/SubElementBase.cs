using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Reflection;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class SubElementBase : IDisposable, IMenuManager
    {
        public SubElementBase(string name)
        {
            Name = name;
        }

        public virtual void Dispose()
        {
            ParentSubElementBaseContainer = null;
        }



        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        private ISubElementBaseContainer _parentSubElementBaseContainer;
        public virtual ISubElementBaseContainer ParentSubElementBaseContainer
        {
            get
            {
                return _parentSubElementBaseContainer;
            }
            set
            {
                if (_parentSubElementBaseContainer != value)
                {
                    if (_parentSubElementBaseContainer != null)
                    {
                        _parentSubElementBaseContainer.SubElements.Remove(this);
                    }

                    _parentSubElementBaseContainer = value;

                    if (_parentSubElementBaseContainer != null)
                    {
                        _parentSubElementBaseContainer.SubElements.Add(this);
                    }
                }
            }
        }

        protected abstract void RenderValue(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width, SizeF size);

        public virtual void Render(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width)
        {
            string text = Name;
            g.DrawString(text, font, brush, left, top);
            SizeF size = g.MeasureString(text, font);

            RenderValue(g, pen, brush, font, left, top, width, size);

            size.Height = Math.Max(size.Height, ElementSectionBase.SubElementHeight);
            Size = size;

            g.DrawLine(pen, left, top, left, top + Height);
            g.DrawLine(pen, left, top + Height, left + width, top + Height);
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

                    if (ParentSubElementBaseContainer != null)
                    {
                        ParentSubElementBaseContainer.UpdateSizeForMembers();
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

        public PointF GetPosition()
        {
            if (ParentSubElementBaseContainer != null)
            {
                return ParentSubElementBaseContainer.GetSubElementPositionInDocumentSpace(this);
            }
            else
            {
                return new PointF();
            }
        }





        #region IMenuManager Members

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

        #endregion
    }
}
