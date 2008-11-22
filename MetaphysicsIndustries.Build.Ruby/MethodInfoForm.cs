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
    public partial class MethodInfoForm : Form
    {
        public MethodInfoForm()
        {
            InitializeComponent();
        }

        public MethodInfoForm(MethodInfoElement element)
            : this()
        {
            _element = element;

            namespaceName.Text = _element.Namespace.Name;
            className.Text = _element.Class.Name;
            methodName.Text = _element.Method.Name;
        }

        MethodInfoElement _element;

        private void okButton_Click(object sender, EventArgs e)
        {
            CSharpVerifier verifier = new CSharpVerifier();
            VerificationReport report = new VerificationReport();

            verifier.VerifyName(methodName.Text, null, report);
            verifier.VerifyName(className.Text, null, report);
            verifier.VerifyName(namespaceName.Text, null, report);

            if (report.Count > 0)
            {
                //errors
                //throw new NotImplementedException();
            }
            else
            {
                _element.Method.Name = methodName.Text;
                _element.Class.Name = className.Text;
                _element.Namespace.Name = namespaceName.Text;
            }
        }

    }
}