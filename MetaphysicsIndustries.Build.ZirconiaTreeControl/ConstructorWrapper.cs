
/*****************************************************************************
 *                                                                           *
 *  ConstructorWrapper.cs                                                    *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Constructor objects that exposes useful properties   *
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
    public partial class ConstructorWrapper : ObjectWrapper
    {
        private Build.Constructor _constructor;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Constructor; }
        }
        [BrowsableAttribute(false)]
        public Build.Constructor Constructor
        {
            get { return _constructor; }
        }
        public ConstructorWrapper(Build.Constructor __constructor, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__constructor == null) { throw new ArgumentNullException("__constructor"); }
            _constructor = __constructor;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ConstructorWrapper()
        {
            _constructor = new Build.Constructor();
        }


        [ReadOnlyAttribute(true)]
        public virtual IList<Parameter> Parameters
        {
            get { return Constructor.Parameters; }
        }

        [ReadOnlyAttribute(true)]
        public virtual bool IsStatic
        {
            get { return Constructor.IsStatic; }
        }

        [ReadOnlyAttribute(true)]
        public virtual string Name
        {
            get { return Constructor.Name; }
        }

        public virtual MemberAccessibility Accessibility
        {
            get { return Constructor.Accessibility; }
            set
            {
                if (Constructor.Accessibility != value)
                {
                    Constructor.Accessibility = value;

                    OnAccessibilityChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnAccessibilityChanged(EventArgs e)
        {
            if (AccessibilityChanged != null)
            {
                AccessibilityChanged(this, e);
            }
        }
        public virtual event EventHandler AccessibilityChanged;
    }
}



