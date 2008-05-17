
/*****************************************************************************
 *                                                                           *
 *  LessOrEqualExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LessOrEqualExpression objects that exposes useful    *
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
    public partial class LessOrEqualExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, LessOrEqualExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, LessOrEqualExpressionWrapper.RightOperandDummyType>
    {
        private Build.LessOrEqualExpression _lessorequalexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LessOrEqualExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LessOrEqualExpression LessOrEqualExpression
        {
            get { return _lessorequalexpression; }
        }
        public LessOrEqualExpressionWrapper(Build.LessOrEqualExpression __lessorequalexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__lessorequalexpression == null) { throw new ArgumentNullException("__lessorequalexpression"); }
            _lessorequalexpression = __lessorequalexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LessOrEqualExpressionWrapper()
        {
            _lessorequalexpression = new Build.LessOrEqualExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return LessOrEqualExpression.LeftOperand; }
            set
            {
                if (LessOrEqualExpression.LeftOperand != value)
                {
                    LessOrEqualExpression.LeftOperand = value;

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
            get { return LessOrEqualExpression.RightOperand; }
            set
            {
                if (LessOrEqualExpression.RightOperand != value)
                {
                    LessOrEqualExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, LessOrEqualExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, LessOrEqualExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, LessOrEqualExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, LessOrEqualExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, LessOrEqualExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, LessOrEqualExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



