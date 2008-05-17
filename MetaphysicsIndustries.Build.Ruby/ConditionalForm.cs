using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class ConditionalForm : Form
    {
        public ConditionalForm()
        {
            InitializeComponent();
        }

        public ConditionalForm(ConditionalElement element, List<VariableElement> variables)
            : this()
        {
            _element = element;

            descriptionTextBox.Text = _element.Description;

            conditionControl1.Init(variables);
            conditionControl1.SetSelection(element.LeftVariable, element.ConditionType, element.RightVariable, element.Value, element.RightIsVariable);
        }

        ConditionalElement _element;

        private void okButton_Click(object sender, EventArgs e)
        {
            _element.LeftVariable = conditionControl1.LeftVariable;
            _element.RightVariable = conditionControl1.RightVariable;
            _element.ConditionType = conditionControl1.ConditionType;
            _element.Value = conditionControl1.Value;
            _element.RightIsVariable = conditionControl1.RightIsVariable;

            _element.Description = descriptionTextBox.Text;
        }
    }
}