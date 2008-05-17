using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class ConditionControl : UserControl
    {
        public ConditionControl()
        {
            InitializeComponent();
        }

        public void Init(IEnumerable<VariableElement> variableElements)
        {
            _variables.Clear();
            leftVariableNameComboBox.Items.Clear();
            rightVariableNameComboBox.Items.Clear();

            foreach (VariableElement element in variableElements)
            {
                _variables.Add(element);
                leftVariableNameComboBox.Items.Add(element.Variable.Name);
                rightVariableNameComboBox.Items.Add(element.Variable.Name);
            }
        }

        List<VariableElement> _variables = new List<VariableElement>();

        public void SetSelection(VariableElement left, ConditionType conditionType, VariableElement right, string value, bool rightIsVariable)
        {
            leftVariableNameComboBox.SelectedIndex = -1;
            conditionTypeComboBox.SelectedIndex = -1;
            rightVariableNameComboBox.SelectedIndex = -1;

            if (_variables.Contains(left))
            {
                leftVariableNameComboBox.SelectedIndex = _variables.IndexOf(left);
            }

            conditionTypeComboBox.SelectedIndex = IndexFromConditionType(conditionType);

            if (_variables.Contains(right))
            {
                rightVariableNameComboBox.SelectedIndex = _variables.IndexOf(right);
            }

            variableRadioButton.Checked = rightIsVariable;
            valueRadioButton.Checked = !rightIsVariable;

            valueTextBox.Text = value;
        }

        private void variableRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            rightVariableNameComboBox.Enabled = variableRadioButton.Checked;
            valueTextBox.Enabled = !variableRadioButton.Checked;
        }

        private void valueRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            rightVariableNameComboBox.Enabled = !valueRadioButton.Checked;
            valueTextBox.Enabled = valueRadioButton.Checked;
        }

        private int IndexFromConditionType(ConditionType conditionType)
        {
            switch (conditionType)
            {
                case ConditionType.Equal:
                    return 0;

                case ConditionType.NotEqual: 
                    return 1;

                case ConditionType.Less:
                    return 2;

                case ConditionType.LessOrEqual:
                    return 3;

                case ConditionType.Greater:
                    return 4;

                case ConditionType.GreaterOrEqual:
                    return 5;

                case ConditionType.None:
                    return 6;

                default:
                    return -1;
            }
        }

        private ConditionType ConditionTypeFromIndex(int index)
        {
            ConditionType[] conditions =
                {
                    ConditionType.Equal,
                    ConditionType.NotEqual,
                    ConditionType.Less,
                    ConditionType.LessOrEqual,
                    ConditionType.Greater,
                    ConditionType.GreaterOrEqual,
                    ConditionType.None,
                };

            if (index < 0 || index > 6)
            {
                return ConditionType.None;
            }

            return conditions[index];
        }

        public VariableElement LeftVariable
        {
            get
            {
                if (leftVariableNameComboBox.SelectedIndex < 0 || leftVariableNameComboBox.SelectedIndex > _variables.Count)
                {
                    return null;
                }
                else
                {
                    return _variables[leftVariableNameComboBox.SelectedIndex];
                }
            }
        }

        public VariableElement RightVariable
        {
            get
            {
                if (rightVariableNameComboBox.SelectedIndex < 0 || rightVariableNameComboBox.SelectedIndex > _variables.Count)
                {
                    return null;
                }
                else
                {
                    return _variables[rightVariableNameComboBox.SelectedIndex];
                }
            }
        }

        public ConditionType ConditionType
        {
            get
            {
                return ConditionTypeFromIndex(conditionTypeComboBox.SelectedIndex);
            }
        }

        public bool RightIsVariable
        {
            get
            {
                return variableRadioButton.Checked;
            }
        }

        public string Value
        {
            get
            {
                return valueTextBox.Text;
            }
        }

    }
}
