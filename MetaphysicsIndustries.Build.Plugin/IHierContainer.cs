using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.Shell.Interop;

namespace MetaphysicsIndustries.Build.Plugin
{
    public interface IHierContainer
    {
        public IVsHierarchy Hier
        {
            get;
            set;
        }
    }
}
