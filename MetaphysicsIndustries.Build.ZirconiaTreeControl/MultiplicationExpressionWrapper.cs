
/*****************************************************************************
 *                                                                           *
 *  MultiplicationExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for MultiplicationExpression objects that exposes        *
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
    public partial class MultiplicationExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, MultiplicationExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, MultiplicationExpressionWrapper.RightOperandDummyType>
    {
        private Build.MultiplicationExpression _multiplicationexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return MultiplicationExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.MultiplicationExpression MultiplicationExpression
        {
            get { return _multiplicationexpression; }
        }
        public MultiplicationExpressionWrapper(Build.MultiplicationExpression __multiplicationexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__multiplicationexpression == null) { throw new ArgumentNullException("__multiplicationexpression"); }
            _multiplicationexpression = __multiplicationexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public MultiplicationExpressionWrapper()
        {
            _multiplicationexpression = new Build.MultiplicationExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return MultiplicationExpression.LeftOperand; }
            set
            {
                if (MultiplicationExpression.LeftOperand != value)
                {
                    MultiplicationExpression.LeftOperand = value;

                    OnLeftOperandChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnLeftOperandChanged(EventArgs e)
        {
            if (LeftOperandChanged != null)
            {
                LeftOperandChanged(this, e);
            }
        }
        public virtual event EventHandler LeftOperandChanged;

        public virtual Expression RightOperand
        {
            get { return MultiplicationExpression.RightOperand; }
            set
            {
                if (MultiplicationExpression.RightOperand != value)
                {
                    MultiplicationExpression.RightOperand = value;

                    OnRightOperandChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnRightOperandChanged(EventArgs e)
        {
            if (RightOperandChanged != null)
            {
                RightOperandChanged(this, e);
            }
        }
        public virtual event EventHandler RightOperandChanged;

        private TreeNode _leftOperandNode;
        public TreeNode LeftOperandNode
        {
            get { return _leftOperandNode; }
        }
        public class LeftOperandDummyType { }
        Expression IPropertyRep<Expression, MultiplicationExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, MultiplicationExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, MultiplicationExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, MultiplicationExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, MultiplicationExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, MultiplicationExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



