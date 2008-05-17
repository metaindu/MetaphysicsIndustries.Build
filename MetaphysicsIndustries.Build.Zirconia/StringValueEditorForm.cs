using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StringValueEditorForm : Form
    {
        public StringValueEditorForm(string initialValue)
            : this(string.Empty, initialValue)
        {
        }
        public StringValueEditorForm(string caption, string initialValue)
        {
            //if (nameContainer == null) { throw new ArgumentNullException("nameContainer"); }

            InitializeComponent();

            _stringValue = initialValue;

            if (!string.IsNullOrEmpty(caption))
            {
                Text = caption;
            }
        }

        private void StringValueEditorForm_Load(object sender, EventArgs e)
        {
            nameTextBox.Text = _stringValue;
            nameTextBox.Focus();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            _stringValue = nameTextBox.Text;
        }

        private string _stringValue;
        public string StringValue
        {
            get { return nameTextBox.Text; }
        }
    }
}