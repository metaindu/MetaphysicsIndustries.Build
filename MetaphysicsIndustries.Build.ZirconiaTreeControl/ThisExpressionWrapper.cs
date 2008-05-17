
/*****************************************************************************
 *                                                                           *
 *  ThisExpressionWrapper.cs                                                 *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ThisExpression objects that exposes useful           *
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
    public partial class ThisExpressionWrapper : ObjectWrapper
    {
        private Build.ThisExpression _thisexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ThisExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.ThisExpression ThisExpression
        {
            get { return _thisexpression; }
        }
        public ThisExpressionWrapper(Build.ThisExpression __thisexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__thisexpression == null) { throw new ArgumentNullException("__thisexpression"); }
            _thisexpression = __thisexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ThisExpressionWrapper()
        {
            _thisexpression = new Build.ThisExpression();
        }

    }
}



