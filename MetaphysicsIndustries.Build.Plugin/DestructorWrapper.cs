
/*****************************************************************************
 *                                                                           *
 *  DestructorWrapper.cs                                                     *
 *  17 February 2007                                                         *
 *  Date Generated: 25 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build.Plugin                              *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Destructor objects that exposes useful properties    *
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
    public partial class DestructorWrapper : ObjectWrapper
    {
        private Build.Destructor _destructor;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Destructor; }
        }
        [BrowsableAttribute(false)]
        public Build.Destructor Destructor
        {
            get { return _destructor; }
        }
        public DestructorWrapper(Build.Destructor __destructor, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__destructor == null) { throw new ArgumentNullException("__destructor"); }
            _destructor = __destructor;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DestructorWrapper()
        {
            _destructor = new Build.Destructor();
        }


        public virtual bool IsVirtual
        {
            get { return Destructor.IsVirtual; }
            set
            {
                if (Destructor.IsVirtual != value)
                {
                    Destructor.IsVirtual = value;

                    OnIsVirtualChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsVirtualChanged(EventArgs e)
        {
            if (IsVirtualChanged != null)
            {
                IsVirtualChanged(this, e);
            }
        }
        public virtual event EventHandler IsVirtualChanged;

        [ReadOnlyAttribute(true)]
        public virtual string Name
        {
            get { return Destructor.Name; }
        }

        [ReadOnlyAttribute(true)]
        public virtual MemberAccessibility Accessibility
        {
            get { return Destructor.Accessibility; }
        }
    }
}



