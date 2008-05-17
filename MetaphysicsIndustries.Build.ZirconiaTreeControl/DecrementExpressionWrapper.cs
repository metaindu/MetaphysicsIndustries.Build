
/*****************************************************************************
 *                                                                           *
 *  DecrementExpressionWrapper.cs                                            *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for DecrementExpression objects that exposes useful      *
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
    public partial class DecrementExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, DecrementExpressionWrapper.OperandDummyType>
    {
        private Build.DecrementExpression _decrementexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return DecrementExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.DecrementExpression DecrementExpression
        {
            get { return _decrementexpression; }
        }
        public DecrementExpressionWrapper(Build.DecrementExpression __decrementexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__decrementexpression == null) { throw new ArgumentNullException("__decrementexpression"); }
            _decrementexpression = __decrementexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DecrementExpressionWrapper()
        {
            _decrementexpression = new Build.DecrementExpression();
        }


        public virtual Expression Operand
        {
            get { return DecrementExpression.Operand; }
            set
            {
                if (DecrementExpression.Operand != value)
                {
                    DecrementExpression.Operand = value;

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
        Expression IPropertyRep<Expression, DecrementExpressionWrapper.OperandDummyType>.Property
        {
            get { return Operand; }
            set { Operand = value; }
        }
        private PropertyRepWrapper<Expression, DecrementExpressionWrapper.OperandDummyType> _operandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _operandNode = GetNewTreeNode("Operand");
            _operandRepWrapper = new PropertyRepWrapper<Expression, DecrementExpressionWrapper.OperandDummyType>(this);
            _operandNode.Tag = _operandRepWrapper;
            parentNode.Nodes.Add(_operandNode);

        }
    }
}



