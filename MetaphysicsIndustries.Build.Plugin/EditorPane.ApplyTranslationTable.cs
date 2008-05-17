//
// EditorPane.ApplyTranslationTable.cs
//

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.TextManager.Interop;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using MetaphysicsIndustries.Build;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Build.ZirconiaTreeControl;

using IServiceProvider = System.IServiceProvider;
using IOleServiceProvider = Microsoft.VisualStudio.OLE.Interop.IServiceProvider;
using VSStd97CmdID = Microsoft.VisualStudio.VSConstants.VSStd97CmdID;

namespace MetaphysicsIndustries.Build.Plugin
{
    /// <summary>
    /// This control host the editor (an extended RichTextBox) and is responsible for
    /// handling the commands targeted to the editor as well as saving and loading
    /// the document. This control also implement the search and replace functionalities.
    /// </summary>
    public sealed partial class EditorPane : System.Windows.Forms.UserControl,
                                IVsPersistDocData,
                                IPersistFileFormat,
                                IOleCommandTarget,
                                IVsWindowPane,
                                IVsFindTarget,
                                IVsDocDataFileChangeControl,
                                IVsFileChangeEvents,
                                IZirconiaContainer
    {
        //Dictionary<CodeFile, HierNodeInfo> FileToInfo;
        //Dictionary<uint, HierNodeInfo> IdToInfo;
        //Dictionary<string, HierNodeInfo> FilenameToInfo;

        //public void ApplyTranslationTable()
        //{
        //    //if (FileToInfo == null) { FileToInfo = new Dictionary<CodeFile, HierNodeInfo>(); }
        //    //if (IdToInfo == null) { IdToInfo = new Dictionary<uint, HierNodeInfo>(); }
        //    //if (FilenameToInfo == null) { FilenameToInfo = new Dictionary<string, HierNodeInfo>(StringComparer.OrdinalIgnoreCase); }

        //    //Set<Interface> ints;
        //    //ints = new Set<Interface>();
        //    //GatherInterfaces(this.textBox1.Project.GlobalNamespace, ints);

        //    //Set<CodeFile> files;
        //    //files = new Set<CodeFile>();

        //    //foreach (Interface i in ints)
        //    //{
        //    //    if (i is Class)
        //    //    {
        //    //        Class c = i as Class;
        //    //        files.Add(c.Source);
        //    //    }
        //    //    files.Add(i.Header);
        //    //}

        //    //string directory;
        //    ////object o;
        //    ////this.Hier.GetProperty(this.ItemId, (int)__VSHPROPID.VSHPROPID_Name, out o);
        //    //(this.Hier as IVsProject).GetMkDocument(this.ItemId, out directory);
        //    ////directory = (string)(o);
        //    //directory = System.IO.Path.GetDirectoryName(directory);

        //    //foreach (CodeFile cf in files)
        //    //{
        //    //    HierNodeInfo hni;

        //    //    if (FileToInfo.ContainsKey(cf) && FileToInfo[cf].Id != VSConstants.VSITEMID_NIL)
        //    //    {
        //    //        hni = FileToInfo[cf];
        //    //        if (FilenameToInfo.ContainsKey(hni.Filename) && FilenameToInfo[hni.Filename] == hni)
        //    //        {
        //    //            //it is the same file
        //    //        }
        //    //        else
        //    //        {
        //    //            //the file was renamed
        //    //            //rename the node in the hierarchy
        //    //            //rename the file on disk
        //    //            this.Hier.SetProperty(hni.Id, (int)__VSHPROPID.VSHPROPID_Name, cf.Filename);
        //    //            string from;
        //    //            string to;
        //    //            from = System.IO.Path.GetFullPath(directory + "\\" + hni.Filename);
        //    //            to = System.IO.Path.GetFullPath(directory + "\\" + cf.Filename);
        //    //            System.IO.File.Move(from, to);
        //    //        }
        //    //    }
        //    //    else
        //    //    {
        //    //        //a new file
        //    //        //add a node to the hierarchy
        //    //        //create the file on disk
        //    //        //  (no need to worry about overwriting files because the
        //    //        //   name checker will already have done this)

        //    //        string s;
        //    //        s = cf.Filename;

        //    //        System.IO.FileStream fs;
        //    //        string s2;
        //    //        s2 = System.IO.Path.GetFullPath(directory + "\\" + s);
        //    //        fs = System.IO.File.Create(s2);
        //    //        fs.Close();

        //    //        string[] sr = { s2 };
        //    //        VSADDRESULT[] ar = new VSADDRESULT[1];
        //    //        int ret;

        //    //        EditorPane ep;
        //    //        IVsProject p;
        //    //        ep = this;// (this.Parent as EditorPane);
        //    //        p = (ep.Hier as IVsProject);
        //    //        ret = p.AddItem(ep.ItemId, VSADDITEMOPERATION.VSADDITEMOP_OPENFILE, null, 1, sr, (IntPtr)0, ar);


        //    //    }
        //    //}

        //    ////enumerate through the hier nodes, see what's in the hier but
        //    ////  has no hni. remove those nodes.

        //}
    }
}