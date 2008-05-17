
/*****************************************************************************
 *                                                                           *
 *  BitwiseAndAssignmentExpressionWrapper.cs                                 *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseAndAssignmentExpression objects that          *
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
    public partial class BitwiseAndAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseAndAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitwiseAndAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitwiseAndAssignmentExpression _bitwiseandassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseAndAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseAndAssignmentExpression BitwiseAndAssignmentExpression
        {
            get { return _bitwiseandassignmentexpression; }
        }
        public BitwiseAndAssignmentExpressionWrapper(Build.BitwiseAndAssignmentExpression __bitwiseandassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwiseandassignmentexpression == null) { throw new ArgumentNullException("__bitwiseandassignmentexpression"); }
            _bitwiseandassignmentexpression = __bitwiseandassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseAndAssignmentExpressionWrapper()
        {
            _bitwiseandassignmentexpression = new Build.BitwiseAndAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitwiseAndAssignmentExpression.LeftOperand; }
            set
            {
                if (BitwiseAndAssignmentExpression.LeftOperand != value)
                {
                    BitwiseAndAssignmentExpression.LeftOperand = value;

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
            get { return BitwiseAndAssignmentExpression.RightOperand; }
            set
            {
                if (BitwiseAndAssignmentExpression.RightOperand != value)
                {
                    BitwiseAndAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitwiseAndAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseAndAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitwiseAndAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseAndAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseAndAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseAndAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



