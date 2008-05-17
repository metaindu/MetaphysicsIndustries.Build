
/*****************************************************************************
 *                                                                           *
 *  StringLiteralExpressionWrapper.cs                                        *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for StringLiteralExpression objects that exposes         *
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
    public partial class StringLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.StringLiteralExpression _stringliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return StringLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.StringLiteralExpression StringLiteralExpression
        {
            get { return _stringliteralexpression; }
        }
        public StringLiteralExpressionWrapper(Build.StringLiteralExpression __stringliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__stringliteralexpression == null) { throw new ArgumentNullException("__stringliteralexpression"); }
            _stringliteralexpression = __stringliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public StringLiteralExpressionWrapper()
        {
            _stringliteralexpression = new Build.StringLiteralExpression();
        }


        public virtual string Value
        {
            get { return StringLiteralExpression.Value; }
            set
            {
                if (StringLiteralExpression.Value != value)
                {
                    StringLiteralExpression.Value = value;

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



