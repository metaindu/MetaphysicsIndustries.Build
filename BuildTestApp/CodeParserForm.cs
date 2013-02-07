using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.TestApp
{
    public partial class CodeParserForm : Form
    {
        public CodeParserForm()
        {
            InitializeComponent();
        }

        private void _parseButton_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    Project proj = CSharpParser.ParseCode(_codeTextBox.Text);
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(this, "There was an error while parsing the code: \r\n" + ee.ToString());
            //}
        }
    }
}