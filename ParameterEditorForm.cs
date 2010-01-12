using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build
{
    public partial class ParameterEditorForm : Form
    {
        public ParameterEditorForm(Parameter param)
        {
            InitializeComponent();

            _parameterType = (param.Type==null?SystemTypes.Void:param.Type);
            _nameTextBox.Text = param.Name;
            _noModifierRadio.Checked=true;
            _outModifierRadio.Checked = param.IsOutParameter;
            _refModifierRadio.Checked = param.IsRefParameter;
        }

        private Build.Type _parameterType;
        public Build.Type ParameterType
        {
            get { return _parameterType; }
        }

        public string ParameterName
        {
            get { return _nameTextBox.Text; }
        }

        public bool IsOutParameter
        {
            get { return _outModifierRadio.Checked; }
        }

        public bool IsRefParameter
        {
            get { return _refModifierRadio.Checked; }
        }

        private void chooseButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm form = new TypeSelectionForm();

            form.Result = _parameterType;

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _parameterType = form.Result;
            }
        }
    }
}