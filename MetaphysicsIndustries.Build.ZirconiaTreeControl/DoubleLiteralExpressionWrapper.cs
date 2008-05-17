
/*****************************************************************************
 *                                                                           *
 *  DoubleLiteralExpressionWrapper.cs                                        *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for DoubleLiteralExpression objects that exposes         *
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
    public partial class DoubleLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.DoubleLiteralExpression _doubleliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return DoubleLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.DoubleLiteralExpression DoubleLiteralExpression
        {
            get { return _doubleliteralexpression; }
        }
        public DoubleLiteralExpressionWrapper(Build.DoubleLiteralExpression __doubleliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__doubleliteralexpression == null) { throw new ArgumentNullException("__doubleliteralexpression"); }
            _doubleliteralexpression = __doubleliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DoubleLiteralExpressionWrapper()
        {
            _doubleliteralexpression = new Build.DoubleLiteralExpression();
        }


        public virtual double Value
        {
            get { return DoubleLiteralExpression.Value; }
            set
            {
                if (DoubleLiteralExpression.Value != value)
                {
                    DoubleLiteralExpression.Value = value;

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



