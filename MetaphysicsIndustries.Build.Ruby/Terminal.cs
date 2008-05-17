using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class Terminal
    {
        //public Terminal(FlowChartElement parentElement)
        //    : this(parentElement, string.Empty)
        //{
        //}

        public Terminal(RubyElement parentElement, string name)
        {
            if (parentElement == null) { throw new ArgumentNullException("parentElement"); }
            if (string.IsNullOrEmpty(name)) { throw new ArgumentNullException("name"); }

            _parentElement = parentElement;
            _name = name;
        }

        private RubyElement _parentElement;
        public RubyElement ParentElement
        {
          get { return _parentElement;}
        }

        private RubyPath _path;

        public RubyPath Path
        {
            get { return _path; }
            set
            {
                if (_path != value)
                {
                    if (_path != null) { ParentElement.Outbound.Remove(_path); }

                    _path = value;

                    if (_path != null) { ParentElement.Outbound.Add(_path); }
                }
            }
        }

        public RubyElement Next
        {
            get
            {
                if (Path == null)
                {
                    return null;
                }
                else
                {
                    return Path.To as RubyElement;
                }
            }
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

    }
}
