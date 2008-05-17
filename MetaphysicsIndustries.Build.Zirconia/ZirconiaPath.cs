using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ZirconiaPath : Path
    {
        public ZirconiaPath(SubElementBase subElement)
        {
            _subElement = subElement;
        }

        private ZirconiaPathState _state;
        public ZirconiaPathState State
        {
            get { return _state; }
            set { _state = value; }
        }

        private SubElementBase _subElement;
        public SubElementBase SubElement
        {
            get { return _subElement; }
        }
    }
}
