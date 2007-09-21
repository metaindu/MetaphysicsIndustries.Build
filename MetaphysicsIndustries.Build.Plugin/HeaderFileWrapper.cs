/*****************************************************************************
 *                                                                           *
 *  HeaderFileWrapper.cs                                                     *
 *  17 February 2007                                                         *
 *  Date Generated: 20 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build.Plugin                              *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for HeaderFile objects that exposes useful properties    *
 *    to the component model and the Property Browser window.                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Plugin
{
    public class HeaderFileWrapper : ObjectWrapper
    {
        protected Build.HeaderFile _headerfile;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return HeaderFile; }
        }
        [BrowsableAttribute(false)]
        public Build.HeaderFile HeaderFile
        {
            get { return _headerfile; }
        }
        public HeaderFileWrapper(Build.HeaderFile __headerfile, TreeNode node)
        {
            if (__headerfile == null) { throw new ArgumentNullException("__headerfile"); }
            _headerfile = __headerfile;
            Node = node;
            InitExtraNodes(node);
        }
        public HeaderFileWrapper()
        {
            _headerfile = new Build.HeaderFile();
        }


        [ReadOnlyAttribute(true)]
        public virtual string Filename
        {
            get { return HeaderFile.Filename; }
            set
            {
                if (HeaderFile.Filename != value)
                {
                    HeaderFile.Filename = value;

                    OnFilenameChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnFilenameChanged(EventArgs e)
        {
            if (FilenameChanged != null)
            {
                FilenameChanged(this, e);
            }
        }
        public virtual event EventHandler FilenameChanged;

        [ReadOnlyAttribute(true)]
        public virtual string Extension
        {
            get { return HeaderFile.Extension; }
        }
    }
}



