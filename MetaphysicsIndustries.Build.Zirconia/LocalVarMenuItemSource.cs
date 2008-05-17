using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class LocalVarMenuItemSource : SingleMenuItemSource<LocalVar, LocalVar, LocalVarInfoManager>
    {
        public LocalVarMenuItemSource()
            : base("Local Variable")
        {
        }
    }
}
