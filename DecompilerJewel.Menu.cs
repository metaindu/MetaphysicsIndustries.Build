using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using MetaphysicsIndustries.Utilities;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        private ToolStripMenuItem _decompileItem = new ToolStripMenuItem("Decompile a method...");
        public ToolStripMenuItem DecompileItem
        {
            get { return _decompileItem; }
        }

        protected override void SetupContextMenuItems()
        {
            DecompileItem.Click += new EventHandler(DecompileItem_Click);
        }

        void DecompileItem_Click(object sender, EventArgs e)
        {
            MethodSelectionForm form = new MethodSelectionForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                if (!(form.Result is SystemMethod))
                {
                    MessageBox.Show("You must select a compiled method.");
                    return;
                }

                MethodInfo mi = ((SystemMethod)form.Result).InternalMethod;

                ShowDisassembly(mi);
            }
        }

        private void ShowDisassembly(MethodInfo mi)
        {
            Entities.Clear();
            Elements.Clear();
            Paths.Clear();

            Disassembler dis = new Disassembler();
            DisassemblyManager man;
            IlStatement[] statements = dis.Disassemble(mi, out man);

            Dictionary<IlStatement, JewelElement> matchup = new Dictionary<IlStatement, JewelElement>();

            int k = 0;
            float lasty = 100;
            foreach (IlStatement ilst in statements)
            {
                JewelElement elem = new JewelElement();
                elem.IlStatement = ilst;
                elem.DisassemblyManager = man;
                elem.Location = new Vector(100, lasty + 50 + 10 * (elem.Receivers.Count + 1));
                matchup[ilst] = elem;
                lasty = elem.Y;
                this.Elements.Add(elem);
                k++;
            }

            Stack<IlStatement> stack = new Stack<IlStatement>();

            int i;
            foreach (IlStatement ilst in statements)
            {
                JewelElement elem = matchup[ilst];

                for (i = ilst.StackItemsPopped - 1; i >= 0; i--)
                {
                    JewelPath path = new JewelPath();
                    JewelElement from = matchup[stack.Pop()];
                    elem.Receivers[i].Sources.Add(from.Source);
                    path.From = from;
                    path.To = elem;
                    path.FromSource = from.Source;
                    path.ToReceiver = elem.Receivers[i];
                    Paths.Add(path);
                }
                for (i = 0; i < ilst.StackItemsPushed; i++)
                {
                    stack.Push(ilst);
                }

                if (ilst is BranchIlStatement)
                {
                    BranchIlStatement br = (ilst as BranchIlStatement);

                    JewelElement target = matchup[br.Target];

                    BranchPath path = new BranchPath();

                    path.From = elem;
                    path.To = target;
                    Paths.Add(path);
                }
            }
        }

        protected override void UpdateContextMenuItems()
        {
        }

    }
}

