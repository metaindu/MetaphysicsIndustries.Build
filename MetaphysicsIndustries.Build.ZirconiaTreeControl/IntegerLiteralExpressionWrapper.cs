
/*****************************************************************************
 *                                                                           *
 *  IntegerLiteralExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for IntegerLiteralExpression objects that exposes        *
 *    useful properties to the component model and the Property Browser      *
 *    window.                                                                *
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
    public partial class IntegerLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.IntegerLiteralExpression _integerliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return IntegerLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.IntegerLiteralExpression IntegerLiteralExpression
        {
            get { return _integerliteralexpression; }
        }
        public IntegerLiteralExpressionWrapper(Build.IntegerLiteralExpression __integerliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__integerliteralexpression == null) { throw new ArgumentNullException("__integerliteralexpression"); }
            _integerliteralexpression = __integerliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public IntegerLiteralExpressionWrapper()
        {
            _integerliteralexpression = new Build.IntegerLiteralExpression();
        }


        public virtual long Value
        {
            get { return IntegerLiteralExpression.Value; }
            set
            {
                if (IntegerLiteralExpression.Value != value)
                {
                    IntegerLiteralExpression.Value = value;

                    OnValueChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnValueChanged(EventArgs e)
        {
            if (ValueChanged != null)
            {
                ValueChanged(this, e);
            }
        }
        public virtual event EventHandler ValueChanged;
    }
}



