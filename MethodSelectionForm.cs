using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build
{
    public partial class MethodSelectionForm : Form
    {
        public MethodSelectionForm()
        {
            InitializeComponent();

            Type = SystemTypes.Object;
            Result = _type.GetMethodByName("ToString");

        }

        List<Method> _methods = new List<Method>();

        private Type _type;
        protected Type Type
        {
            get { return _type; }
            set
            {
                if (value != _type)
                {
                    _type = value;

                    comboBox1.SelectedIndex = -1;
                    comboBox1.Items.Clear();
                    _methods.Clear();
                    _methods.AddRange(Type.Methods);
                    _methods.Sort();

                    foreach (Method m in _methods)
                    {
                        string s = m.Name + "(" + 
                            string.Join(
                            ", ", 
                            Array.ConvertAll<Parameter, string>(
                                m.Parameters.ToArray(), 
                                delegate(Parameter param) { return param.Type.Name; })) + 
                            ")";

                        comboBox1.Items.Add(s);
                    }
                }
            }
        }


        private Method _result;
        public Method Result
        {
            get { return _result; }
            set
            {
                if (Type != value.ParentType)
                {
                    Type = value.ParentType;
                }

                _result = value;

                if (comboBox1.SelectedIndex == -1 || _methods.IndexOf(_result) != comboBox1.SelectedIndex)
                {
                    comboBox1.SelectedIndex = _methods.IndexOf(_result);
                }
            }
        }

        private void _selectTypeButton_Click(object sender, EventArgs e)
        {
            TypeSelectionForm form = new TypeSelectionForm();

            form.Result = Type;

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                Type = form.Result;
            }
        }

        private void MethodSelectionForm_Load(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex==-1)
            {
                Result = null;
            }
            else
            {
                Result = _methods[comboBox1.SelectedIndex];
            }
        }
    }
}