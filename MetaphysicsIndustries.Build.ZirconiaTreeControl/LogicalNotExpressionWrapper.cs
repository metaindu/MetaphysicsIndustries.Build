
/*****************************************************************************
 *                                                                           *
 *  LogicalNotExpressionWrapper.cs                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LogicalNotExpression objects that exposes useful     *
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
    public partial class LogicalNotExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, LogicalNotExpressionWrapper.OperandDummyType>
    {
        private Build.LogicalNotExpression _logicalnotexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LogicalNotExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LogicalNotExpression LogicalNotExpression
        {
            get { return _logicalnotexpression; }
        }
        public LogicalNotExpressionWrapper(Build.LogicalNotExpression __logicalnotexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__logicalnotexpression == null) { throw new ArgumentNullException("__logicalnotexpression"); }
            _logicalnotexpression = __logicalnotexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LogicalNotExpressionWrapper()
        {
            _logicalnotexpression = new Build.LogicalNotExpression();
        }


        public virtual Expression Operand
        {
            get { return LogicalNotExpression.Operand; }
            set
            {
                if (LogicalNotExpression.Operand != value)
                {
                    LogicalNotExpression.Operand = value;

                    OnOperandChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnOperandChanged(EventArgs e)
        {
            if (OperandChanged != null)
            {
                OperandChanged(this, e);
            }
        }
        public virtual event EventHandler OperandChanged;

        private TreeNode _operandNode;
        public TreeNode OperandNode
        {
            get { return _operandNode; }
        }
        public class OperandDummyType { }
        Expression IPropertyRep<Expression, LogicalNotExpressionWrapper.OperandDummyType>.Property
        {
            get { return Operand; }
            set { Operand = value; }
        }
        private PropertyRepWrapper<Expression, LogicalNotExpressionWrapper.OperandDummyType> _operandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _operandNode = GetNewTreeNode("Operand");
            _operandRepWrapper = new PropertyRepWrapper<Expression, LogicalNotExpressionWrapper.OperandDummyType>(this);
            _operandNode.Tag = _operandRepWrapper;
            parentNode.Nodes.Add(_operandNode);

        }
    }
}



