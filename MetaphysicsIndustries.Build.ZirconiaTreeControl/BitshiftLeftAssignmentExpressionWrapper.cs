
/*****************************************************************************
 *                                                                           *
 *  BitshiftLeftAssignmentExpressionWrapper.cs                               *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitshiftLeftAssignmentExpression objects that        *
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
    public partial class BitshiftLeftAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitshiftLeftAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitshiftLeftAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitshiftLeftAssignmentExpression _bitshiftleftassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitshiftLeftAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitshiftLeftAssignmentExpression BitshiftLeftAssignmentExpression
        {
            get { return _bitshiftleftassignmentexpression; }
        }
        public BitshiftLeftAssignmentExpressionWrapper(Build.BitshiftLeftAssignmentExpression __bitshiftleftassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitshiftleftassignmentexpression == null) { throw new ArgumentNullException("__bitshiftleftassignmentexpression"); }
            _bitshiftleftassignmentexpression = __bitshiftleftassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitshiftLeftAssignmentExpressionWrapper()
        {
            _bitshiftleftassignmentexpression = new Build.BitshiftLeftAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitshiftLeftAssignmentExpression.LeftOperand; }
            set
            {
                if (BitshiftLeftAssignmentExpression.LeftOperand != value)
                {
                    BitshiftLeftAssignmentExpression.LeftOperand = value;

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
            get { return BitshiftLeftAssignmentExpression.RightOperand; }
            set
            {
                if (BitshiftLeftAssignmentExpression.RightOperand != value)
                {
                    BitshiftLeftAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitshiftLeftAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftLeftAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitshiftLeftAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftLeftAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftLeftAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftLeftAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



