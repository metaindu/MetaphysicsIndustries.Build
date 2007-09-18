using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class VerificationReportEntry
    {
        public VerificationReportEntry(string description, object objectOfInterest)
        {
            _description = description;
            _objectOfInterest = objectOfInterest;
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private object _objectOfInterest;
        public object ObjectOfInterest
        {
            get { return _objectOfInterest; }
            set { _objectOfInterest = value; }
        }
    }
}
