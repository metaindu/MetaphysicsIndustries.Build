
/*****************************************************************************
 *                                                                           *
 *  EmeraldControl.Input.cs                                                  *
 *  4 February 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A specialized form of the Crystalline control that constructs state      *
 *    graphs.                                                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Emerald
{
    public partial class EmeraldControl : CrystallineControl
    {
        protected override void ProcessMouseDoubleClick(MouseEventArgs e)
        {
            base.ProcessMouseDoubleClick(e);
        }

        protected override void ProcessMouseDown(MouseEventArgs e)
        {
            base.ProcessMouseDown(e);
        }

        protected override void ProcessMouseMove(MouseEventArgs e)
        {
            base.ProcessMouseMove(e);
        }

        protected override void ProcessMouseUp(MouseEventArgs e)
        {
            base.ProcessMouseUp(e);
        }
    }
}

