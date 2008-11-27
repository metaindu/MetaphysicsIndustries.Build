using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Sapphire
{
    public class SapphireSaveSet
    {
        private List<SapphireElement> _elements = new List<SapphireElement>();
        public List<SapphireElement> Elements { get { return _elements; } }

        private List<SapphirePath> _paths = new List<SapphirePath>();
        public List<SapphirePath> Paths { get { return _paths; } }

        //private List<SapphireElement> _elements;
        //public List<SapphireElement> Elements { get { return _elements; } }

        //private List<SapphireElement> _elements;
        //public List<SapphireElement> Elements { get { return _elements; } }

    }
}
