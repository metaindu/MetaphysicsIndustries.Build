using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class ForLoopForm : Form
    {
        public ForLoopForm()
        {
            InitializeComponent();
        }

        public ForLoopForm(ForLoopElement element, List<VariableElement> variables)
            : this()
        {
            _element = element;
            _variables = variables;

            foreach (VariableElement var in variables)
            {
                string name = var.Variable.Name;
                variableComboBox.Items.Add(name);
                startVariableComboBox.Items.Add(name);
                endVariableComboBox.Items.Add(name);
                stepVariableComboBox.Items.Add(name);

                if (element.Variable == var)
                {
                    variableComboBox.SelectedIndex = variableComboBox.Items.Count - 1;
                }
                if (element.Variable == var)
                {
                    startVariableComboBox.SelectedIndex = startVariableComboBox.Items.Count - 1;
                }
                if (element.Variable == var)
                {
                    endVariableComboBox.SelectedIndex = endVariableComboBox.Items.Count - 1;
                }
                if (element.Variable == var)
                {
                    stepVariableComboBox.SelectedIndex = stepVariableComboBox.Items.Count - 1;
                }
            }

            if (element.StartIsVariable)
            {
                startIsVariable.Checked = true;
            }
            else
            {
                startIsVariable2.Checked = true;
            }

            if (element.EndIsVariable)
            {
                endIsVariable.Checked = true;
            }
            else
            {
                endIsVariable2.Checked = true;
            }

            if (element.StepIsVariable)
            {
                stepIsVariable.Checked = true;
            }
            else
            {
                stepIsVariable2.Checked = true;
            }

            startNumericUpDown.Value = element.StartValue;
            endNumericUpDown.Value = element.EndValue;
            stepNumericUpDown.Value = element.StepValue;
        }

        ForLoopElement _element;
        List<VariableElement> _variables;

        private void okButton_Click(object sender, EventArgs e)
        {
            if (variableComboBox.SelectedIndex < 0 || variableComboBox.SelectedIndex > _variables.Count)
            {
                _element.Variable = null;
            }
            else
            {
                _element.Variable = _variables[variableComboBox.SelectedIndex];
            }

            if (startVariableComboBox.SelectedIndex < 0 || startVariableComboBox.SelectedIndex > _variables.Count)
            {
                _element.StartVariable = null;
            }
            else
            {
                _element.StartVariable = _variables[startVariableComboBox.SelectedIndex];
            }

            if (endVariableComboBox.SelectedIndex < 0 || endVariableComboBox.SelectedIndex > _variables.Count)
            {
                _element.EndVariable = null;
            }
            else
            {
                _element.EndVariable = _variables[endVariableComboBox.SelectedIndex];
            }

            if (stepVariableComboBox.SelectedIndex < 0 || stepVariableComboBox.SelectedIndex > _variables.Count)
            {
                _element.StepVariable = null;
            }
            else
            {
                _element.StepVariable = _variables[stepVariableComboBox.SelectedIndex];
            }

            _element.StartIsVariable = startIsVariable.Checked;
            _element.EndIsVariable = endIsVariable.Checked;
            _element.StepIsVariable = stepIsVariable.Checked;

            _element.StartValue = (int)startNumericUpDown.Value;
            _element.EndValue = (int)endNumericUpDown.Value;
            _element.StepValue = (int)stepNumericUpDown.Value;
        }

        private void startIsVariable_CheckedChanged(object sender, EventArgs e)
        {
            startVariableComboBox.Enabled = startIsVariable.Checked;
            startNumericUpDown.Enabled = !startIsVariable.Checked;
        }
        private void startIsVariable2_CheckedChanged(object sender, EventArgs e)
        {
            startVariableComboBox.Enabled = !startIsVariable2.Checked;
            startNumericUpDown.Enabled = startIsVariable2.Checked;
        }


        private void endIsVariable_CheckedChanged(object sender, EventArgs e)
        {
            endVariableComboBox.Enabled = endIsVariable.Checked;
            endNumericUpDown.Enabled = !endIsVariable.Checked;
        }
        private void endIsVariable2_CheckedChanged(object sender, EventArgs e)
        {
            endVariableComboBox.Enabled = !endIsVariable2.Checked;
            endNumericUpDown.Enabled = endIsVariable2.Checked;
        }


        private void stepIsVariable_CheckedChanged(object sender, EventArgs e)
        {
            stepVariableComboBox.Enabled = stepIsVariable.Checked;
            stepNumericUpDown.Enabled = !stepIsVariable.Checked;
        }
        private void stepIsVariable2_CheckedChanged(object sender, EventArgs e)
        {
            stepVariableComboBox.Enabled = !stepIsVariable2.Checked;
            stepNumericUpDown.Enabled = stepIsVariable2.Checked;
        }
    }
}