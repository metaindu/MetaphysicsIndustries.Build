using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NamespaceMenuItemSource : SingleMenuItemSource<Namespace, Namespace, NamespaceInfoManager>
    {
        public NamespaceMenuItemSource()
            : base("Namespace")
        {
        }
    }
}
