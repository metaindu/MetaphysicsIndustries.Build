using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class ForeachLoopForm : Form
    {
        public ForeachLoopForm()
        {
            InitializeComponent();
        }

        public ForeachLoopForm(ForeachLoopElement element, IEnumerable<LocalVarElement> localVars, IEnumerable<ParameterElement> parameters)
            : this()
        {
            _element = element;
            _localVars.AddRange(localVars);
            _parameters.AddRange(parameters);

            foreach (ParameterElement var in _parameters)
            {
                collectionComboBox.Items.Add(var.Parameter.Name);

                if (element.Collection != null && element.Collection.Variable == var.Parameter)
                {
                    collectionComboBox.SelectedIndex = collectionComboBox.Items.Count - 1;
                }
            }

            foreach (LocalVarElement var in _localVars)
            {
                variableComboBox.Items.Add(var.LocalVar.Name);
                collectionComboBox.Items.Add(var.LocalVar.Name);

                if (element.LocalVar != null && element.LocalVar.LocalVar == var.LocalVar)
                {
                    variableComboBox.SelectedIndex = variableComboBox.Items.Count - 1;
                }
                if (element.Collection != null && element.Collection.Variable == var.LocalVar)
                {
                    collectionComboBox.SelectedIndex = collectionComboBox.Items.Count - 1;
                }
            }
        }

        ForeachLoopElement _element;
        List<LocalVarElement> _localVars = new List<LocalVarElement>();
        List<ParameterElement> _parameters = new List<ParameterElement>();

        private void okButton_Click(object sender, EventArgs e)
        {
            if (variableComboBox.SelectedIndex < 0)
            {
                _element.LocalVar = null;
            }
            else
            {
                _element.LocalVar = _localVars[variableComboBox.SelectedIndex];
            }

            if (collectionComboBox.SelectedIndex >= _parameters.Count)
            {
                _element.Collection = _localVars[collectionComboBox.SelectedIndex - _parameters.Count];
            }
            else if (collectionComboBox.SelectedIndex >= 0)
            {
                _element.Collection = _parameters[collectionComboBox.SelectedIndex];
            }
            else
            {
                _element.Collection = null;
            }
        }
    }
}