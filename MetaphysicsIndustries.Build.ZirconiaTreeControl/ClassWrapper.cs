
/*****************************************************************************
 *                                                                           *
 *  ClassWrapper.cs                                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Class objects that exposes useful properties to      *
 *    the component model and the Property Browser window.                   *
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
    public partial class ClassWrapper : ObjectWrapper
    {
        private Build.Class _class;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Class; }
        }
        [BrowsableAttribute(false)]
        public Build.Class Class
        {
            get { return _class; }
        }
        public ClassWrapper(Build.Class __class, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__class == null) { throw new ArgumentNullException("__class"); }
            _class = __class;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ClassWrapper()
        {
            _class = new Build.Class();
        }


        public virtual string Description
        {
            get { return Class.Description; }
            set
            {
                if (Class.Description != value)
                {
                    Class.Description = value;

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
            get { return Class.Name; }
            set
            {
                if (Class.Name != value)
                {
                    Class.Name = value;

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



