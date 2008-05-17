
/*****************************************************************************
 *                                                                           *
 *  TypeWrapper.cs                                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Type objects that exposes useful properties to the   *
 *    component model and the Property Browser window.                       *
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
    public partial class TypeWrapper : ObjectWrapper
    {
        private Build.Type _type;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Type; }
        }
        [BrowsableAttribute(false)]
        public Build.Type Type
        {
            get { return _type; }
        }
        public TypeWrapper(Build.Type __type, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__type == null) { throw new ArgumentNullException("__type"); }
            _type = __type;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public TypeWrapper()
        {
        }


        public virtual string Name
        {
            get { return Type.Name; }
            set
            {
                if (Type.Name != value)
                {
                    Type.Name = value;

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



