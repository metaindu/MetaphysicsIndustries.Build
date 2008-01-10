using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiBuild_TestProject2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Parent p1 = new Parent();
            Parent p2 = new Parent();

            Child c1 = new Child();
            Child c2 = new Child();

            p1.Children.Add(c1);
            c2.ParentParent = p1;
            c2.ParentParent = p2;
            p2.Children.Add(c1);
        }
    }
}