
/*****************************************************************************
 *                                                                           *
 *  NullExpressionWrapper.cs                                                 *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for NullExpression objects that exposes useful           *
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
    public partial class NullExpressionWrapper : ObjectWrapper
    {
        private Build.NullExpression _nullexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return NullExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.NullExpression NullExpression
        {
            get { return _nullexpression; }
        }
        public NullExpressionWrapper(Build.NullExpression __nullexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__nullexpression == null) { throw new ArgumentNullException("__nullexpression"); }
            _nullexpression = __nullexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public NullExpressionWrapper()
        {
            _nullexpression = new Build.NullExpression();
        }

    }
}



