
/*****************************************************************************
 *                                                                           *
 *  GreaterOrEqualExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for GreaterOrEqualExpression objects that exposes        *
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
    public partial class GreaterOrEqualExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, GreaterOrEqualExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, GreaterOrEqualExpressionWrapper.RightOperandDummyType>
    {
        private Build.GreaterOrEqualExpression _greaterorequalexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return GreaterOrEqualExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.GreaterOrEqualExpression GreaterOrEqualExpression
        {
            get { return _greaterorequalexpression; }
        }
        public GreaterOrEqualExpressionWrapper(Build.GreaterOrEqualExpression __greaterorequalexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__greaterorequalexpression == null) { throw new ArgumentNullException("__greaterorequalexpression"); }
            _greaterorequalexpression = __greaterorequalexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public GreaterOrEqualExpressionWrapper()
        {
            _greaterorequalexpression = new Build.GreaterOrEqualExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return GreaterOrEqualExpression.LeftOperand; }
            set
            {
                if (GreaterOrEqualExpression.LeftOperand != value)
                {
                    GreaterOrEqualExpression.LeftOperand = value;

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
            get { return GreaterOrEqualExpression.RightOperand; }
            set
            {
                if (GreaterOrEqualExpression.RightOperand != value)
                {
                    GreaterOrEqualExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, GreaterOrEqualExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, GreaterOrEqualExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, GreaterOrEqualExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, GreaterOrEqualExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, GreaterOrEqualExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, GreaterOrEqualExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



