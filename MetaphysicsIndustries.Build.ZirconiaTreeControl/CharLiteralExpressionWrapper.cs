
/*****************************************************************************
 *                                                                           *
 *  CharLiteralExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for CharLiteralExpression objects that exposes useful    *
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
    public partial class CharLiteralExpressionWrapper : ObjectWrapper
    {
        private Build.CharLiteralExpression _charliteralexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return CharLiteralExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.CharLiteralExpression CharLiteralExpression
        {
            get { return _charliteralexpression; }
        }
        public CharLiteralExpressionWrapper(Build.CharLiteralExpression __charliteralexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__charliteralexpression == null) { throw new ArgumentNullException("__charliteralexpression"); }
            _charliteralexpression = __charliteralexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public CharLiteralExpressionWrapper()
        {
            _charliteralexpression = new Build.CharLiteralExpression();
        }


        public virtual char Value
        {
            get { return CharLiteralExpression.Value; }
            set
            {
                if (CharLiteralExpression.Value != value)
                {
                    CharLiteralExpression.Value = value;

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



