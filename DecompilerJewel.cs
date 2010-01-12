using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public DecompilerJewel(MethodInfo mi)
            :this()
        {
            _mi = mi;
        }

        MethodInfo _mi;

        public DecompilerJewel()
        {
            InitializeComponent();
        }

        private void DecompilerJewel_Load(object sender, EventArgs e)
        {
            if (_mi != null)
            {
                ShowDisassembly(_mi);
            }
        }

        protected override Pen ChoosePenForPath(Path path)
        {
            if (path is BranchPath)
            {
                return Pens.Red;
            }

            return base.ChoosePenForPath(path);
        }
    }
}

