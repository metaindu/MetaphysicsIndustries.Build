
/*****************************************************************************
 *                                                                           *
 *  BitshiftRightExpressionWrapper.cs                                        *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitshiftRightExpression objects that exposes         *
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
    public partial class BitshiftRightExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitshiftRightExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitshiftRightExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitshiftRightExpression _bitshiftrightexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitshiftRightExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitshiftRightExpression BitshiftRightExpression
        {
            get { return _bitshiftrightexpression; }
        }
        public BitshiftRightExpressionWrapper(Build.BitshiftRightExpression __bitshiftrightexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitshiftrightexpression == null) { throw new ArgumentNullException("__bitshiftrightexpression"); }
            _bitshiftrightexpression = __bitshiftrightexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitshiftRightExpressionWrapper()
        {
            _bitshiftrightexpression = new Build.BitshiftRightExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitshiftRightExpression.LeftOperand; }
            set
            {
                if (BitshiftRightExpression.LeftOperand != value)
                {
                    BitshiftRightExpression.LeftOperand = value;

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
            get { return BitshiftRightExpression.RightOperand; }
            set
            {
                if (BitshiftRightExpression.RightOperand != value)
                {
                    BitshiftRightExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitshiftRightExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftRightExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitshiftRightExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftRightExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftRightExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftRightExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



