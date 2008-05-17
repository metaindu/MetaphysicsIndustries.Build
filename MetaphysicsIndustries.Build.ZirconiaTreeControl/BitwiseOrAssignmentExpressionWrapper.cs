
/*****************************************************************************
 *                                                                           *
 *  BitwiseOrAssignmentExpressionWrapper.cs                                  *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseOrAssignmentExpression objects that exposes   *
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
    public partial class BitwiseOrAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseOrAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitwiseOrAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitwiseOrAssignmentExpression _bitwiseorassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseOrAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseOrAssignmentExpression BitwiseOrAssignmentExpression
        {
            get { return _bitwiseorassignmentexpression; }
        }
        public BitwiseOrAssignmentExpressionWrapper(Build.BitwiseOrAssignmentExpression __bitwiseorassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwiseorassignmentexpression == null) { throw new ArgumentNullException("__bitwiseorassignmentexpression"); }
            _bitwiseorassignmentexpression = __bitwiseorassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseOrAssignmentExpressionWrapper()
        {
            _bitwiseorassignmentexpression = new Build.BitwiseOrAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitwiseOrAssignmentExpression.LeftOperand; }
            set
            {
                if (BitwiseOrAssignmentExpression.LeftOperand != value)
                {
                    BitwiseOrAssignmentExpression.LeftOperand = value;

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
            get { return BitwiseOrAssignmentExpression.RightOperand; }
            set
            {
                if (BitwiseOrAssignmentExpression.RightOperand != value)
                {
                    BitwiseOrAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitwiseOrAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseOrAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitwiseOrAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseOrAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseOrAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseOrAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



