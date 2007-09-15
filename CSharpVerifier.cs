using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class CSharpVerifier : Verifier
    {
        public override void VerifyName(string name, object parentObject, VerificationReport report)
        {
            if (name.Length > 0)
            {
                if (char.IsNumber(name[0]))
                {
                    report.Add(new VerificationReportEntry("Invalid characters in name", parentObject));
                }
            }
            else if (!(parentObject is Namespace && (parentObject as Namespace).ParentNamespace == null ))
            {
                report.Add(new VerificationReportEntry("The name is empty", parentObject));
            }

            if (!(parentObject is Destructor))
            {
                foreach (char ch in name)
                {
                    if (!(char.IsLetterOrDigit(ch) || ch == '_'))
                    {
                        report.Add(new VerificationReportEntry("Invalid characters in name", parentObject));
                    }
                }
            }
        }
    }
}
