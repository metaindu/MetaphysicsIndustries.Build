
/*****************************************************************************
 *                                                                           *
 *  SingleLiteralExpressionWrapper.cs                                        *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for SingleLiteralExpression objects that exposes         *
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
    public partial class SingleLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.SingleLiteralExpression _singleliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return SingleLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.SingleLiteralExpression SingleLiteralExpression
        {
            get { return _singleliteralexpression; }
        }
        public SingleLiteralExpressionWrapper(Build.SingleLiteralExpression __singleliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__singleliteralexpression == null) { throw new ArgumentNullException("__singleliteralexpression"); }
            _singleliteralexpression = __singleliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public SingleLiteralExpressionWrapper()
        {
            _singleliteralexpression = new Build.SingleLiteralExpression();
        }


        public virtual float Value
        {
            get { return SingleLiteralExpression.Value; }
            set
            {
                if (SingleLiteralExpression.Value != value)
                {
                    SingleLiteralExpression.Value = value;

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



