using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Emerald
{
    public partial class EmeraldControl : CrystallineControl
    {
        public EmeraldControl()
        {
            InitializeComponent();
        }

        public override void AddPath(Path pathToAdd)
        {
            if (pathToAdd is EmeraldPath)
            {
                //Framework.
                    AddElement(((EmeraldPath)pathToAdd).StateTransitionBox);
            }

            base.AddPath(pathToAdd);
        }

        public override void RemovePath(Path pathToRemove)
        {
            if (pathToRemove is EmeraldPath)
            {
                //Framework.
                    RemoveElement(((EmeraldPath)pathToRemove).StateTransitionBox);
            }

            base.RemovePath(pathToRemove);
        }

        protected override void ProcessLoad()
        {
            base.ProcessLoad();

            EmeraldPath path = new EmeraldPath();
            AddPath(path);
            path.StateTransitionBox.Text = "10/11";

            EmeraldElement elem = new EmeraldElement("S0");
            elem.Location = new PointF(50, 50);
            AddElement(elem);

            path.From = elem;

            elem = new EmeraldElement("S1");
            elem.Location = new PointF(150, 150);
            AddElement(elem);

            path.To = elem;

            //EmeraldPath path2 = new EmeraldPath();
            //AddPath(path2);
            //path2.StateTransitionBox.Text = "00/00";
            //path2.From = path.From;
            //path2.To = path.From;

            RouteAllPaths();
        }

        protected override void RenderPaths(Graphics g)
        {
            base.RenderPaths(g);
        }

        protected override void RenderBoxes(Graphics g)
        {
            base.RenderBoxes(g);
        }
    }
}

