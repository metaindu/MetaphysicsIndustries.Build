
/*****************************************************************************
 *                                                                           *
 *  MultiplicationAssignmentExpressionWrapper.cs                             *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for MultiplicationAssignmentExpression objects that      *
 *    exposes useful properties to the component model and the Property      *
 *    Browser window.                                                        *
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
    public partial class MultiplicationAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, MultiplicationAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, MultiplicationAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.MultiplicationAssignmentExpression _multiplicationassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return MultiplicationAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.MultiplicationAssignmentExpression MultiplicationAssignmentExpression
        {
            get { return _multiplicationassignmentexpression; }
        }
        public MultiplicationAssignmentExpressionWrapper(Build.MultiplicationAssignmentExpression __multiplicationassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__multiplicationassignmentexpression == null) { throw new ArgumentNullException("__multiplicationassignmentexpression"); }
            _multiplicationassignmentexpression = __multiplicationassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public MultiplicationAssignmentExpressionWrapper()
        {
            _multiplicationassignmentexpression = new Build.MultiplicationAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return MultiplicationAssignmentExpression.LeftOperand; }
            set
            {
                if (MultiplicationAssignmentExpression.LeftOperand != value)
                {
                    MultiplicationAssignmentExpression.LeftOperand = value;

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
            get { return MultiplicationAssignmentExpression.RightOperand; }
            set
            {
                if (MultiplicationAssignmentExpression.RightOperand != value)
                {
                    MultiplicationAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, MultiplicationAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, MultiplicationAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, MultiplicationAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, MultiplicationAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, MultiplicationAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, MultiplicationAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



