using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class SubElement<T> : SubElementBase
    {
        public SubElement(string name, IValueManager<T> valueManager)
            : base(name)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _valueManager = valueManager;
        }

        IValueManager<T> _valueManager;
        protected IValueManager<T> ValueManager
        {
            get { return _valueManager; }
        }

        public override void Dispose()
        {
            Item = default(T);  //rather than SetItem, so we invoke any 
                                //overriding code for interlinking or some such

            base.Dispose();
        }

        public virtual T Item
        {
            get
            {
                return ValueManager.GetValue();
            }
            set { SetItem(value); }
        }

        protected void SetItem(T value)
        {
            ValueManager.ApplyValue(value);
        }

        protected override void RenderValue(Graphics g, Pen pen, Brush brush, Font font, float left, float top, float width, SizeF size)
        {
            RectangleF rect = new RectangleF(left + size.Width + 10, top, width - size.Width - 10, size.Height);

            if (Item != null)
            {
                g.DrawString(Item.ToString(), font, ChooseBrushForValue(), rect);
            }
        }

        protected virtual Brush ChooseBrushForValue()
        {
            return Brushes.DarkBlue;
        }
    }
}
