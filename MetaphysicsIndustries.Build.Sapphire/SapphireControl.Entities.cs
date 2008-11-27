using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Sapphire
{
    public partial class SapphireControl : CrystallineControl
    {
        protected override void InternalRoutePath(Path path)
        {
            if (path is SapphirePath)
            {
            }
            else
            {
                base.InternalRoutePath(path);
            }
        }
    }
}

