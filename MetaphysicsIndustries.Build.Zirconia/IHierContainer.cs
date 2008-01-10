using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.Shell.Interop;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IHierContainer
    {
        IVsHierarchy Hier
        {
            get;
            set;
        }

        uint ItemId
        {
            get;
            set;
        }
    }
}
