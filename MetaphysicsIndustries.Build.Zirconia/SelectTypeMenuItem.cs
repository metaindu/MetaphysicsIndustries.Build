using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class SelectTypeMenuItem : MenuItem
    {
        public override void Click(ZirconiaControl control)
        {
            TypeSelectionForm form = new TypeSelectionForm();

            //set initial selection

            if (form.ShowDialog(control) == System.Windows.Forms.DialogResult.OK)
            {
                //get final selection
            }
        }

        public override string Text
        {
            get { return "Select Type..."; }
        }
    }
}
