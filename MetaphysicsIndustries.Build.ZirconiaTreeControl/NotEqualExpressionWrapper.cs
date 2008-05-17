
/*****************************************************************************
 *                                                                           *
 *  NotEqualExpressionWrapper.cs                                             *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for NotEqualExpression objects that exposes useful       *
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
    public partial class NotEqualExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, NotEqualExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, NotEqualExpressionWrapper.RightOperandDummyType>
    {
        private Build.NotEqualExpression _notequalexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return NotEqualExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.NotEqualExpression NotEqualExpression
        {
            get { return _notequalexpression; }
        }
        public NotEqualExpressionWrapper(Build.NotEqualExpression __notequalexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__notequalexpression == null) { throw new ArgumentNullException("__notequalexpression"); }
            _notequalexpression = __notequalexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public NotEqualExpressionWrapper()
        {
            _notequalexpression = new Build.NotEqualExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return NotEqualExpression.LeftOperand; }
            set
            {
                if (NotEqualExpression.LeftOperand != value)
                {
                    NotEqualExpression.LeftOperand = value;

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
            get { return NotEqualExpression.RightOperand; }
            set
            {
                if (NotEqualExpression.RightOperand != value)
                {
                    NotEqualExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, NotEqualExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, NotEqualExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, NotEqualExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, NotEqualExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, NotEqualExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, NotEqualExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



