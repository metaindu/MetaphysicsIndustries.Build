
/*****************************************************************************
 *                                                                           *
 *  BooleanLiteralExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BooleanLiteralExpression objects that exposes        *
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
    public partial class BooleanLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.BooleanLiteralExpression _booleanliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BooleanLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BooleanLiteralExpression BooleanLiteralExpression
        {
            get { return _booleanliteralexpression; }
        }
        public BooleanLiteralExpressionWrapper(Build.BooleanLiteralExpression __booleanliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__booleanliteralexpression == null) { throw new ArgumentNullException("__booleanliteralexpression"); }
            _booleanliteralexpression = __booleanliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BooleanLiteralExpressionWrapper()
        {
            _booleanliteralexpression = new Build.BooleanLiteralExpression();
        }


        public virtual bool Value
        {
            get { return BooleanLiteralExpression.Value; }
            set
            {
                if (BooleanLiteralExpression.Value != value)
                {
                    BooleanLiteralExpression.Value = value;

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



