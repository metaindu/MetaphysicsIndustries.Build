using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ElementMenuItem<TValue, TItem, TInfo> : MenuItem
        where TValue : ProjectElement
        where TItem : TValue
        where TInfo : InfoManager<TItem>, new()
    {
        public ElementMenuItem(string text, 
            //IValueManager<ZirconiaElement<TValue>> valueManager)
            IConnectionManager connectionManager)
        {
            //if (valueManager == null) { throw new ArgumentNullException("valueManager"); }
            if (connectionManager == null) { throw new ArgumentNullException("sub"); }

            _text = text;
            //_valueManager = valueManager;
            _connectionManager = connectionManager;
        }

        //IValueManager<ZirconiaElement<TValue>> _valueManager;
        IConnectionManager _connectionManager;

        public override void Click(ZirconiaControl control)
        {
            //throw new Exception("The method or operation is not implemented.");

            ZirconiaElement<TItem> elem = CreateElement();

            if (elem.InfoManager is INameContainer)
            {
                ((INameContainer)elem.InfoManager).Name = "Unnamed" + elem.InfoManager.ElementName;
            }

            elem.Location = _connectionManager.GetNewElementLocation();
            control.AddElement(elem);

            _connectionManager.ConnectElement(elem);
        }

        protected virtual ZirconiaElement<TItem> CreateElement()
        {
            return new ZirconiaElement<TItem>(new TInfo());
        }

        private string _text;
        public override string Text
        {
            get { return _text; }
        }

    }
}
