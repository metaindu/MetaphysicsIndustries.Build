using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PrimitiveSubElement<T> : SubElement<T>
    {
        public PrimitiveSubElement(string name, IValueManager<T> valueManager)
            : base(name, valueManager)
        {
            if (!(typeof(T).IsPrimitive))
            {
                throw new InvalidOperationException("Type parameter given to PrimitiveSubElement<T> is not a primitive type.");
            }
        }

        public override void DefaultClick(object sender, EventArgs e, ZirconiaControl control)
        {
            string value = ValueManager.GetValue().ToString();

            StringValueEditorForm form = new StringValueEditorForm(value);
            if (form.ShowDialog(control) == DialogResult.OK)
            {
                T t = (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFromString(form.StringValue);
                ValueManager.ApplyValue(t);
            }
        }
    }
}
