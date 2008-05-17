using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class VariableForm : Form
    {
        public VariableForm()
        {
            InitializeComponent();
        }

        public VariableForm(VariableElement element)
            : this()
        {
            _element = element;
        }

        VariableElement _element;
        Build.Type _selectedType;

        private void VariableForm_Load(object sender, EventArgs e)
        {
            if (_element != null)
            {
                Build.Type type = _element.Variable.Type;

                SetSelectedType(type);

                nameTextBox.Text = _element.Variable.Name;

                if (_element is LocalVarElement)
                {
                    declarationCheckBox.Enabled = true;
                    declarationCheckBox.Checked = (_element as LocalVarElement).LocalVar.GenerateDeclaration; 
                }
                else
                {
                    declarationCheckBox.Enabled = false;
                    declarationCheckBox.Checked = true;
                }
            }
        }

        private void SetSelectedType(Build.Type type)
        {
            CSharpRenderer renderer = new CSharpRenderer();
            StringBuilder sb = new StringBuilder();

            _selectedType = type;
            renderer.RenderTypeReference(type, null, sb);
            typeNameTextBox.Text = sb.ToString();
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm tsf = new TypeSelectionForm();

            if (tsf.ShowDialog(this) == DialogResult.OK)
            {
                SetSelectedType(tsf.Result);
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            _element.Variable.Type = _selectedType;
            _element.Variable.Name = nameTextBox.Text;
            if (_element is LocalVarElement)
            {
                (_element as LocalVarElement).LocalVar.GenerateDeclaration = declarationCheckBox.Checked;
            }
        }
    }
}