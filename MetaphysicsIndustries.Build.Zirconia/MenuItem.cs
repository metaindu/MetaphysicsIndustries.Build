using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class MenuItem
    {
        //public MenuItem()
        //{
        //    //_item = new ToolStripMenuItem();
        //    //_item.Text = Text;
        //    //_item.Click += new EventHandler(Click);
        //}

        protected class MenuItemClickProxy
        {
            public MenuItemClickProxy(MenuItem menuItem, ZirconiaControl control, PointF lastRightClickInDocument)
            {
                if (control == null) { throw new ArgumentNullException("control"); }
                if (menuItem == null) { throw new ArgumentNullException("menuItem"); }

                _menuItem = menuItem;
                _control = control;
                _lastRightClickInDocument = lastRightClickInDocument;
            }

            MenuItem _menuItem;
            ZirconiaControl _control;
            PointF _lastRightClickInDocument;

            public void Click(object sender, EventArgs e)
            {
                _menuItem.Click(_control);
                _control.Invalidate();
            }
        }

        public virtual ToolStripItem CreateItem(ZirconiaControl control, PointF locationInDocumentSpace)
        {
            return BaseCreateItem(control, locationInDocumentSpace);
        }

        private ToolStripMenuItem BaseCreateItem(ZirconiaControl control, PointF locationInDocumentSpace)
        {
            MenuItemClickProxy proxy = new MenuItemClickProxy(this, control, locationInDocumentSpace);
            ToolStripMenuItem item = new ToolStripMenuItem(Text);
            item.Click += new EventHandler(proxy.Click);
            item.Checked = IsChecked;

            return item;
        }

        public abstract void Click(ZirconiaControl control);

        public abstract string Text { get; }

        private bool _isChecked = false;
        public bool IsChecked
        {
            get { return _isChecked; }
            set { _isChecked = value; }
        }
    }
}
