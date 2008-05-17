using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StringMenuManager : MenuManager
    {
        public StringMenuManager(IValueManager<string> valueManager)
        {
            if (valueManager == null) { throw new ArgumentNullException("valueManager"); }

            _valueManager = valueManager;
        }

        IValueManager<string> _valueManager;

        public override void DefaultClick(object sender, EventArgs e, ZirconiaControl control)
        {
            string value = _valueManager.GetValue();

            StringValueEditorForm form = new StringValueEditorForm(value);
            form.ShowDialog(control);

            _valueManager.ApplyValue(form.StringValue);
        }
    }
}
