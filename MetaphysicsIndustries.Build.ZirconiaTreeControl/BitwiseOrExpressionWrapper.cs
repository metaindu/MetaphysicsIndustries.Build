
/*****************************************************************************
 *                                                                           *
 *  BitwiseOrExpressionWrapper.cs                                            *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseOrExpression objects that exposes useful      *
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
    public partial class BitwiseOrExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseOrExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitwiseOrExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitwiseOrExpression _bitwiseorexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseOrExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseOrExpression BitwiseOrExpression
        {
            get { return _bitwiseorexpression; }
        }
        public BitwiseOrExpressionWrapper(Build.BitwiseOrExpression __bitwiseorexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwiseorexpression == null) { throw new ArgumentNullException("__bitwiseorexpression"); }
            _bitwiseorexpression = __bitwiseorexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseOrExpressionWrapper()
        {
            _bitwiseorexpression = new Build.BitwiseOrExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitwiseOrExpression.LeftOperand; }
            set
            {
                if (BitwiseOrExpression.LeftOperand != value)
                {
                    BitwiseOrExpression.LeftOperand = value;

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
            get { return BitwiseOrExpression.RightOperand; }
            set
            {
                if (BitwiseOrExpression.RightOperand != value)
                {
                    BitwiseOrExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitwiseOrExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseOrExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitwiseOrExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseOrExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseOrExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseOrExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



