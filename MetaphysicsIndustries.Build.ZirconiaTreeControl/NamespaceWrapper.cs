
/*****************************************************************************
 *                                                                           *
 *  NamespaceWrapper.cs                                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Namespace objects that exposes useful properties     *
 *    to the component model and the Property Browser window.                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public partial class NamespaceWrapper : ObjectWrapper
    {
        private Build.Namespace _namespace;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Namespace; }
        }
        [BrowsableAttribute(false)]
        public Build.Namespace Namespace
        {
            get { return _namespace; }
        }
        public NamespaceWrapper(Build.Namespace __namespace, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__namespace == null) { throw new ArgumentNullException("__namespace"); }
            _namespace = __namespace;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public NamespaceWrapper()
        {
            _namespace = new Build.Namespace();
        }


        public virtual string Name
        {
            get { return Namespace.Name; }
            set
            {
                if (Namespace.Name != value)
                {
                    Namespace.Name = value;

                    OnNameChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnNameChanged(EventArgs e)
        {
            if (NameChanged != null)
            {
                NameChanged(this, e);
            }
        }
        public virtual event EventHandler NameChanged;
    }
}



