//
// EditorPane.BuildTranslationTable.cs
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

        public void GatherTypes(Namespace ns, Set<Type> types)
        {
            foreach (Namespace ns2 in ns.Namespaces)
            {
                GatherTypes(ns2, types);
            }
            foreach (Type type in ns.Types)
            {
                types.Add(type);
            }
        }

        public void BuildTranslationTable()
        {
            //if (FileToInfo == null) { FileToInfo = new Dictionary<CodeFile,HierNodeInfo>(); }
            //if (IdToInfo == null) { IdToInfo = new Dictionary<uint, HierNodeInfo>(); }
            //if (FilenameToInfo == null) { FilenameToInfo = new Dictionary<string, HierNodeInfo>(StringComparer.OrdinalIgnoreCase); }

            //FileToInfo.Clear();
            //IdToInfo.Clear();
            //FilenameToInfo.Clear();

            //Set<Interface> ints;
            //ints = new Set<Interface>();

            //Set<HierNodeInfo> hnis;
            //hnis = new Set<HierNodeInfo>();
            
            //GatherInterfaces(this.textBox1.Project.GlobalNamespace, ints);
            //foreach (Interface i in ints)
            //{
            //    HierNodeInfo hni;
            //    if (i is Class)
            //    {
            //        Class c;
            //        c = i as Class;

            //        hni = new HierNodeInfo();
            //        hni.Id = VSConstants.VSITEMID_NIL;
            //        hni.File = c.Source;
            //        hni.Filename = c.Source.Filename;
            //        hnis.Add(hni);

            //        FilenameToInfo[c.Source.Filename] = hni;
            //        FileToInfo[c.Source] = hni;
            //    }

            //    hni = new HierNodeInfo();
            //    hni.Id = VSConstants.VSITEMID_NIL;
            //    hni.File = i.Header;
            //    hni.Filename = i.Header.Filename;
            //    hnis.Add(hni);

            //    FilenameToInfo[i.Header.Filename] = hni;
            //    FileToInfo[i.Header] = hni;
            //}

            //object o;
            //uint id;
            //this.Hier.GetProperty(this.ItemId, (int)__VSHPROPID.VSHPROPID_FirstChild, out o);

            //id = (uint)((int)(o));
            //while (id != VSConstants.VSITEMID_NIL)
            //{
            //    string s;
            //    this.Hier.GetProperty(id, (int)__VSHPROPID.VSHPROPID_Name, out o);
            //    s = (string)(o);
            //    s = System.IO.Path.GetFileName(s);

            //    //!@#$
            //    //what if a node is in the hierarchy, but no class or file exists for it?
            //    //  { FilenameToInfo.Contains(s) == false }
            //    //  probably just remove it from the hierarchy. use a Set<>, remove all
            //    //  marked for removal AFTER we've enumerated through the hierarchy.
            //    //what if a file is present in the Project, but no node exists for it
            //    //  in the hierarchy?
            //    //  { IdToInfo.Contains(s) == false after enumerating through the hierarchy }
            //    //  add a node to the hierarchy for the project. might also use a Set<>
            //    //  here, just so we're not cramming a lot of stuff into the while-loop.

            //    if (FilenameToInfo.ContainsKey(s))
            //    {
            //        IdToInfo[id] = FilenameToInfo[s];
            //        IdToInfo[id].Id = id;
            //    }

            //    this.Hier.GetProperty(this.ItemId, (int)__VSHPROPID.VSHPROPID_NextSibling, out o);
            //    id = (uint)((int)(o));
            //}

            ////update hierarchy as needed


            //ints.Clear();
            //string s2;
            //s2 = "";
            //foreach (HierNodeInfo hni in hnis)
            //{
            //    string s3 = hni.Filename;
            //    uint id2 = hni.Id;
            //    s2 += hni.Filename + ", " + hni.Id.ToString() + "\r\n";
            //}
            //MessageBox.Show(s2);
        }
    }
}




