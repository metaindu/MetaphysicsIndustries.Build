
/*****************************************************************************
 *                                                                           *
 *  ValueExpressionWrapper.cs                                                *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ValueExpression objects that exposes useful          *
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
    public partial class ValueExpressionWrapper : ObjectWrapper
    {
        private Build.ValueExpression _valueexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ValueExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.ValueExpression ValueExpression
        {
            get { return _valueexpression; }
        }
        public ValueExpressionWrapper(Build.ValueExpression __valueexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__valueexpression == null) { throw new ArgumentNullException("__valueexpression"); }
            _valueexpression = __valueexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ValueExpressionWrapper()
        {
            _valueexpression = new Build.ValueExpression();
        }

    }
}



