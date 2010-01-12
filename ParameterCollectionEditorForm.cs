using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build
{
    public partial class ParameterCollectionEditorForm : Form
    {
        public ParameterCollectionEditorForm(params Parameter[] paramList)
        {
            InitializeComponent();

            foreach (Parameter p in paramList)
            {
                Parameter p2 = new Parameter(p.Type, p.Name);

                p2.IsOutParameter = p.IsOutParameter;
                p2.IsRefParameter = p.IsRefParameter;

                _parameters.Add(p2);
            }
        }

        List<Parameter> _parameters = new List<Parameter>();

        private void ParameterCollectionEditorForm_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach(Parameter p in _parameters)
            {
                AddItem(p);
            }
        }

        private void AddItem(Parameter p)
        {
            string s = GetItemText(p);

            listBox1.Items.Add(s);
        }

        private static string GetItemText(Parameter p)
        {
            CSharpRenderer renderer = new CSharpRenderer();

            return string.Format("{2}{0} {1}", renderer.RenderTypeReference(p.Type, null), p.Name,
                                    (p.IsRefParameter ? "ref " : (p.IsOutParameter ? "out " : string.Empty)));
        }

        private void UpdateItem(int index)
        {
            string s = GetItemText(_parameters[index]);

            if (listBox1.SelectedIndex == index)
            {
                listBox1.Items[index] = s;
                listBox1.SelectedIndex = index;
            }
            else
            {
                listBox1.Items[index] = s;
            }
        }

        private void _addButton_Click(object sender, EventArgs e)
        {
            Parameter p = new Parameter(SystemTypes.Void, string.Empty);

            ParameterEditorForm form = new ParameterEditorForm(p);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                p.Type = form.ParameterType;
                p.Name = form.ParameterName;
                p.IsOutParameter = form.IsOutParameter;
                p.IsRefParameter = form.IsRefParameter;

                AddItem(p);
            }
        }

        private void _editButton_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            Parameter p = _parameters[index];

            ParameterEditorForm form = new ParameterEditorForm(p);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                p.Type = form.ParameterType;
                p.Name = form.ParameterName;
                p.IsOutParameter = form.IsOutParameter;
                p.IsRefParameter = form.IsRefParameter;

                UpdateItem(index);
            }
     }

        private void _deleteButton_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            _parameters.RemoveAt(index);
            listBox1.Items.RemoveAt(index);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            if (index == -1)
            {
                _editButton.Enabled = false;
                _deleteButton.Enabled = false;
                _moveDownButton.Enabled = false;
                _moveUpButton.Enabled = false;
            }
            else if (index == 0)
            {
                _editButton.Enabled = true;
                _deleteButton.Enabled = true;
                _moveDownButton.Enabled = true;
                _moveUpButton.Enabled = false;
            }
            else if (index == listBox1.Items.Count - 1)
            {
                _editButton.Enabled = true;
                _deleteButton.Enabled = true;
                _moveDownButton.Enabled = false;
                _moveUpButton.Enabled = true;
            }
            else
            {
                _editButton.Enabled = true;
                _deleteButton.Enabled = true;
                _moveDownButton.Enabled = true;
                _moveUpButton.Enabled = true;
            }
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            _editButton_Click(sender, e);
        }
    }
}