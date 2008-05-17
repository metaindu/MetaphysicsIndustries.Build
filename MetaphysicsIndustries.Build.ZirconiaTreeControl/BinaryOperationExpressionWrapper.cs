
/*****************************************************************************
 *                                                                           *
 *  BinaryOperationExpressionWrapper.cs                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BinaryOperationExpression objects that exposes       *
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
    public partial class BinaryOperationExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BinaryOperationExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BinaryOperationExpressionWrapper.RightOperandDummyType>
    {
        private Build.BinaryOperationExpression _binaryoperationexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BinaryOperationExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BinaryOperationExpression BinaryOperationExpression
        {
            get { return _binaryoperationexpression; }
        }
        public BinaryOperationExpressionWrapper(Build.BinaryOperationExpression __binaryoperationexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__binaryoperationexpression == null) { throw new ArgumentNullException("__binaryoperationexpression"); }
            _binaryoperationexpression = __binaryoperationexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BinaryOperationExpressionWrapper()
        {
        }


        public virtual Expression LeftOperand
        {
            get { return BinaryOperationExpression.LeftOperand; }
            set
            {
                if (BinaryOperationExpression.LeftOperand != value)
                {
                    BinaryOperationExpression.LeftOperand = value;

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
            get { return BinaryOperationExpression.RightOperand; }
            set
            {
                if (BinaryOperationExpression.RightOperand != value)
                {
                    BinaryOperationExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BinaryOperationExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BinaryOperationExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BinaryOperationExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BinaryOperationExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BinaryOperationExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BinaryOperationExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



