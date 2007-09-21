/*****************************************************************************
 *                                                                           *
 *  SourceFileWrapper.cs                                                     *
 *  17 February 2007                                                         *
 *  Date Generated: 20 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build.Plugin                              *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for SourceFile objects that exposes useful properties    *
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
    public class SourceFileWrapper : ObjectWrapper
    {
        protected Build.SourceFile _sourcefile;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return SourceFile; }
        }
        [BrowsableAttribute(false)]
        public Build.SourceFile SourceFile
        {
            get { return _sourcefile; }
        }
        public SourceFileWrapper(Build.SourceFile __sourcefile, TreeNode node)
        {
            if (__sourcefile == null) { throw new ArgumentNullException("__sourcefile"); }
            _sourcefile = __sourcefile;
            Node = node;
            InitExtraNodes(node);
        }
        public SourceFileWrapper()
        {
            _sourcefile = new Build.SourceFile();
        }


        [ReadOnlyAttribute(true)]
        public virtual string Filename
        {
            get { return SourceFile.Filename; }
            set
            {
                if (SourceFile.Filename != value)
                {
                    SourceFile.Filename = value;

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
            get { return SourceFile.Extension; }
        }
    }
}



