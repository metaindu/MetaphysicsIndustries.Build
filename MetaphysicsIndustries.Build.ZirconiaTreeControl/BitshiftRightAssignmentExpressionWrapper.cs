
/*****************************************************************************
 *                                                                           *
 *  BitshiftRightAssignmentExpressionWrapper.cs                              *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitshiftRightAssignmentExpression objects that       *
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
    public partial class BitshiftRightAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitshiftRightAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitshiftRightAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitshiftRightAssignmentExpression _bitshiftrightassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitshiftRightAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitshiftRightAssignmentExpression BitshiftRightAssignmentExpression
        {
            get { return _bitshiftrightassignmentexpression; }
        }
        public BitshiftRightAssignmentExpressionWrapper(Build.BitshiftRightAssignmentExpression __bitshiftrightassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitshiftrightassignmentexpression == null) { throw new ArgumentNullException("__bitshiftrightassignmentexpression"); }
            _bitshiftrightassignmentexpression = __bitshiftrightassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitshiftRightAssignmentExpressionWrapper()
        {
            _bitshiftrightassignmentexpression = new Build.BitshiftRightAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitshiftRightAssignmentExpression.LeftOperand; }
            set
            {
                if (BitshiftRightAssignmentExpression.LeftOperand != value)
                {
                    BitshiftRightAssignmentExpression.LeftOperand = value;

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
            get { return BitshiftRightAssignmentExpression.RightOperand; }
            set
            {
                if (BitshiftRightAssignmentExpression.RightOperand != value)
                {
                    BitshiftRightAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitshiftRightAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftRightAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitshiftRightAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftRightAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftRightAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftRightAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



