using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class SelectTypeMenuItem : MenuItem
    {
        public SelectTypeMenuItem(IConnectionManager connectionManager)
        {
            if (connectionManager == null) { throw new ArgumentNullException("connectionManager"); }
							
            _connectionManager = connectionManager;
        }

        private IConnectionManager _connectionManager;

        public override void Click(ZirconiaControl control)
        {
            TypeSelectionForm form = new TypeSelectionForm();

            ZirconiaSubElement<Type> zsm = (ZirconiaSubElement<Type>)_connectionManager;

            //set initial selection
            form.Result = zsm.ValueManager.GetValue();
            zsm.ContainingElement.ProjectElementBase.ParentProject.GatherTypes(form.ProjectTypes);

            if (form.ShowDialog(control) == System.Windows.Forms.DialogResult.OK)
            {
                if (form.ProjectTypes.Contains(form.Result))
                {
                    //if it's a project type
                    //find the ZE
                    //connect
                    
                    _connectionManager.ConnectElement(((ZirconiaControl)(zsm.ParentSubElementBaseContainer.ContainingElement.Framework.ParentControl)).GetElement(form.Result));
                }
                else
                {
                    //set the value
                    zsm.ValueManager.ApplyValue(form.Result);
                }
            }
        }

        public override string Text
        {
            get { return "Select Type..."; }
        }
    }
}
