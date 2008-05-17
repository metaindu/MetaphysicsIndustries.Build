
/*****************************************************************************
 *                                                                           *
 *  GreaterThanExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for GreaterThanExpression objects that exposes useful    *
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
    public partial class GreaterThanExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, GreaterThanExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, GreaterThanExpressionWrapper.RightOperandDummyType>
    {
        private Build.GreaterThanExpression _greaterthanexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return GreaterThanExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.GreaterThanExpression GreaterThanExpression
        {
            get { return _greaterthanexpression; }
        }
        public GreaterThanExpressionWrapper(Build.GreaterThanExpression __greaterthanexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__greaterthanexpression == null) { throw new ArgumentNullException("__greaterthanexpression"); }
            _greaterthanexpression = __greaterthanexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public GreaterThanExpressionWrapper()
        {
            _greaterthanexpression = new Build.GreaterThanExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return GreaterThanExpression.LeftOperand; }
            set
            {
                if (GreaterThanExpression.LeftOperand != value)
                {
                    GreaterThanExpression.LeftOperand = value;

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
            get { return GreaterThanExpression.RightOperand; }
            set
            {
                if (GreaterThanExpression.RightOperand != value)
                {
                    GreaterThanExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, GreaterThanExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, GreaterThanExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, GreaterThanExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, GreaterThanExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, GreaterThanExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, GreaterThanExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



