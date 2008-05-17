
/*****************************************************************************
 *                                                                           *
 *  StaticConstructorWrapper.cs                                              *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for StaticConstructor objects that exposes useful        *
 *    properties to the component model and the Property Browser window.     *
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
    public partial class StaticConstructorWrapper : ObjectWrapper
    {
        private Build.StaticConstructor _staticconstructor;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return StaticConstructor; }
        }
        [BrowsableAttribute(false)]
        public Build.StaticConstructor StaticConstructor
        {
            get { return _staticconstructor; }
        }
        public StaticConstructorWrapper(Build.StaticConstructor __staticconstructor, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__staticconstructor == null) { throw new ArgumentNullException("__staticconstructor"); }
            _staticconstructor = __staticconstructor;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public StaticConstructorWrapper()
        {
            _staticconstructor = new Build.StaticConstructor();
        }


        [ReadOnlyAttribute(true)]
        public virtual bool IsStatic
        {
            get { return StaticConstructor.IsStatic; }
        }

        [ReadOnlyAttribute(true)]
        public virtual MemberAccessibility Accessibility
        {
            get { return StaticConstructor.Accessibility; }
        }

        [ReadOnlyAttribute(true)]
        public virtual string Name
        {
            get { return StaticConstructor.Name; }
        }
    }
}



