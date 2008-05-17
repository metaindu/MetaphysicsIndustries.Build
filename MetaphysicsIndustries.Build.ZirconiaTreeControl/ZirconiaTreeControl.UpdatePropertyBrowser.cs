//
// ZirconiaTreeControl.UpdatePropertyBrowser.cs
//

using System;
//using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;
using Microsoft.VisualStudio.Shell;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class ZirconiaTreeControl : UserControl//RichTextBox
    {
        void UpdatePropertyBrowser()
        {
            //NodeType nt;
            //nt = this.CalcNodeType(treeView1.SelectedNode);

                if (ParentPane.ProvidesExtendedServices)
                {
            ITrackSelection track;
                track = (this.ParentPane).GetVsService(typeof(STrackSelection)) as ITrackSelection;
                if (track != null)
                {
                    List<object> list = new List<object>();
                    list.Add(treeView1.SelectedNode.Tag);

                    SelectionContainer  sel = new SelectionContainer();
                    sel.SelectableObjects = list;
                    sel.SelectedObjects = list;
                    track.OnSelectChange(sel);
                }
            }
        }
    }
}



