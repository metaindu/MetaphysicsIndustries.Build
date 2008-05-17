using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.Shell.Interop;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public interface IZirconiaContainer
    {
        bool ProvidesExtendedServices { get; }

        void MarkAsDirty();
        void MarkAsNotDirty();
        object GetVsService(System.Type serviceType);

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
