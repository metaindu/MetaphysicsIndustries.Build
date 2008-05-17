
/*****************************************************************************
 *                                                                           *
 *  TernaryConditionalExpressionWrapper.cs                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for TernaryConditionalExpression objects that exposes    *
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
    public partial class TernaryConditionalExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, TernaryConditionalExpressionWrapper.ConditionalDummyType>,
        IPropertyRep<Expression, TernaryConditionalExpressionWrapper.TrueExpressionDummyType>,
        IPropertyRep<Expression, TernaryConditionalExpressionWrapper.FalseExpressionDummyType>
    {
        private Build.TernaryConditionalExpression _ternaryconditionalexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return TernaryConditionalExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.TernaryConditionalExpression TernaryConditionalExpression
        {
            get { return _ternaryconditionalexpression; }
        }
        public TernaryConditionalExpressionWrapper(Build.TernaryConditionalExpression __ternaryconditionalexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__ternaryconditionalexpression == null) { throw new ArgumentNullException("__ternaryconditionalexpression"); }
            _ternaryconditionalexpression = __ternaryconditionalexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public TernaryConditionalExpressionWrapper()
        {
            _ternaryconditionalexpression = new Build.TernaryConditionalExpression();
        }


        public virtual Expression TrueExpression
        {
            get { return TernaryConditionalExpression.TrueExpression; }
            set
            {
                if (TernaryConditionalExpression.TrueExpression != value)
                {
                    TernaryConditionalExpression.TrueExpression = value;

                    OnTrueExpressionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnTrueExpressionChanged(EventArgs e)
        {
            if (TrueExpressionChanged != null)
            {
                TrueExpressionChanged(this, e);
            }
        }
        public virtual event EventHandler TrueExpressionChanged;

        public virtual Expression Conditional
        {
            get { return TernaryConditionalExpression.Conditional; }
            set
            {
                if (TernaryConditionalExpression.Conditional != value)
                {
                    TernaryConditionalExpression.Conditional = value;

                    OnConditionalChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnConditionalChanged(EventArgs e)
        {
            if (ConditionalChanged != null)
            {
                ConditionalChanged(this, e);
            }
        }
        public virtual event EventHandler ConditionalChanged;

        public virtual Expression FalseExpression
        {
            get { return TernaryConditionalExpression.FalseExpression; }
            set
            {
                if (TernaryConditionalExpression.FalseExpression != value)
                {
                    TernaryConditionalExpression.FalseExpression = value;

                    OnFalseExpressionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnFalseExpressionChanged(EventArgs e)
        {
            if (FalseExpressionChanged != null)
            {
                FalseExpressionChanged(this, e);
            }
        }
        public virtual event EventHandler FalseExpressionChanged;

        private TreeNode _conditionalNode;
        public TreeNode ConditionalNode
        {
            get { return _conditionalNode; }
        }
        public class ConditionalDummyType { }
        Expression IPropertyRep<Expression, TernaryConditionalExpressionWrapper.ConditionalDummyType>.Property
        {
            get { return Conditional; }
            set { Conditional = value; }
        }
        private PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.ConditionalDummyType> _conditionalRepWrapper;

        private TreeNode _trueExpressionNode;
        public TreeNode TrueExpressionNode
        {
            get { return _trueExpressionNode; }
        }
        public class TrueExpressionDummyType { }
        Expression IPropertyRep<Expression, TernaryConditionalExpressionWrapper.TrueExpressionDummyType>.Property
        {
            get { return TrueExpression; }
            set { TrueExpression = value; }
        }
        private PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.TrueExpressionDummyType> _trueExpressionRepWrapper;

        private TreeNode _falseExpressionNode;
        public TreeNode FalseExpressionNode
        {
            get { return _falseExpressionNode; }
        }
        public class FalseExpressionDummyType { }
        Expression IPropertyRep<Expression, TernaryConditionalExpressionWrapper.FalseExpressionDummyType>.Property
        {
            get { return FalseExpression; }
            set { FalseExpression = value; }
        }
        private PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.FalseExpressionDummyType> _falseExpressionRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _conditionalNode = GetNewTreeNode("Conditional");
            _conditionalRepWrapper = new PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.ConditionalDummyType>(this);
            _conditionalNode.Tag = _conditionalRepWrapper;
            parentNode.Nodes.Add(_conditionalNode);

            _trueExpressionNode = GetNewTreeNode("TrueExpression");
            _trueExpressionRepWrapper = new PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.TrueExpressionDummyType>(this);
            _trueExpressionNode.Tag = _trueExpressionRepWrapper;
            parentNode.Nodes.Add(_trueExpressionNode);

            _falseExpressionNode = GetNewTreeNode("FalseExpression");
            _falseExpressionRepWrapper = new PropertyRepWrapper<Expression, TernaryConditionalExpressionWrapper.FalseExpressionDummyType>(this);
            _falseExpressionNode.Tag = _falseExpressionRepWrapper;
            parentNode.Nodes.Add(_falseExpressionNode);

        }
    }
}



