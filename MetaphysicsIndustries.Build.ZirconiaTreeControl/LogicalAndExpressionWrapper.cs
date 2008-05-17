
/*****************************************************************************
 *                                                                           *
 *  LogicalAndExpressionWrapper.cs                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LogicalAndExpression objects that exposes useful     *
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
    public partial class LogicalAndExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, LogicalAndExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, LogicalAndExpressionWrapper.RightOperandDummyType>
    {
        private Build.LogicalAndExpression _logicalandexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LogicalAndExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LogicalAndExpression LogicalAndExpression
        {
            get { return _logicalandexpression; }
        }
        public LogicalAndExpressionWrapper(Build.LogicalAndExpression __logicalandexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__logicalandexpression == null) { throw new ArgumentNullException("__logicalandexpression"); }
            _logicalandexpression = __logicalandexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LogicalAndExpressionWrapper()
        {
            _logicalandexpression = new Build.LogicalAndExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return LogicalAndExpression.LeftOperand; }
            set
            {
                if (LogicalAndExpression.LeftOperand != value)
                {
                    LogicalAndExpression.LeftOperand = value;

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
            get { return LogicalAndExpression.RightOperand; }
            set
            {
                if (LogicalAndExpression.RightOperand != value)
                {
                    LogicalAndExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, LogicalAndExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, LogicalAndExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, LogicalAndExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, LogicalAndExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, LogicalAndExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, LogicalAndExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



