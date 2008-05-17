using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class ActionForm : Form
    {
        public ActionForm()
        {
            InitializeComponent();
        }

        public ActionForm(ActionElement actionElement)
            : this()
        {
            _actionElement = actionElement;

            descriptionTextBox.Text = actionElement.Description;
            actionTextBox.Text = actionElement.Action;
        }

        ActionElement _actionElement;

        private void okButton_Click(object sender, EventArgs e)
        {
            _actionElement.Action = actionTextBox.Text;
            _actionElement.Description = descriptionTextBox.Text;
        }
    }
}