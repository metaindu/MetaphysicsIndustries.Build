
/*****************************************************************************
 *                                                                           *
 *  LogicalOrExpressionWrapper.cs                                            *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LogicalOrExpression objects that exposes useful      *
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
    public partial class LogicalOrExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, LogicalOrExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, LogicalOrExpressionWrapper.RightOperandDummyType>
    {
        private Build.LogicalOrExpression _logicalorexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LogicalOrExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LogicalOrExpression LogicalOrExpression
        {
            get { return _logicalorexpression; }
        }
        public LogicalOrExpressionWrapper(Build.LogicalOrExpression __logicalorexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__logicalorexpression == null) { throw new ArgumentNullException("__logicalorexpression"); }
            _logicalorexpression = __logicalorexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LogicalOrExpressionWrapper()
        {
            _logicalorexpression = new Build.LogicalOrExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return LogicalOrExpression.LeftOperand; }
            set
            {
                if (LogicalOrExpression.LeftOperand != value)
                {
                    LogicalOrExpression.LeftOperand = value;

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
            get { return LogicalOrExpression.RightOperand; }
            set
            {
                if (LogicalOrExpression.RightOperand != value)
                {
                    LogicalOrExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, LogicalOrExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, LogicalOrExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, LogicalOrExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, LogicalOrExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, LogicalOrExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, LogicalOrExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



