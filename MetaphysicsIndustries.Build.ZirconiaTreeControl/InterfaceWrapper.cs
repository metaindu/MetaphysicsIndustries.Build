
/*****************************************************************************
 *                                                                           *
 *  InterfaceWrapper.cs                                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Interface objects that exposes useful properties     *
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
    public partial class InterfaceWrapper : ObjectWrapper
    {
        private Build.Interface _interface;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Interface; }
        }
        [BrowsableAttribute(false)]
        public Build.Interface Interface
        {
            get { return _interface; }
        }
        public InterfaceWrapper(Build.Interface __interface, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__interface == null) { throw new ArgumentNullException("__interface"); }
            _interface = __interface;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public InterfaceWrapper()
        {
            _interface = new Build.Interface();
        }


        public virtual TypeVisibility Visibility
        {
            get { return Interface.Visibility; }
            set
            {
                if (Interface.Visibility != value)
                {
                    Interface.Visibility = value;

                    OnVisibilityChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnVisibilityChanged(EventArgs e)
        {
            if (VisibilityChanged != null)
            {
                VisibilityChanged(this, e);
            }
        }
        public virtual event EventHandler VisibilityChanged;

        public virtual string Description
        {
            get { return Interface.Description; }
            set
            {
                if (Interface.Description != value)
                {
                    Interface.Description = value;

                    OnDescriptionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnDescriptionChanged(EventArgs e)
        {
            if (DescriptionChanged != null)
            {
                DescriptionChanged(this, e);
            }
        }
        public virtual event EventHandler DescriptionChanged;

        public virtual string Name
        {
            get { return Interface.Name; }
            set
            {
                if (Interface.Name != value)
                {
                    Interface.Name = value;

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



