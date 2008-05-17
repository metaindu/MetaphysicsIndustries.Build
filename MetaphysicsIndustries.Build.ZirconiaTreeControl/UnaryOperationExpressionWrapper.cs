
/*****************************************************************************
 *                                                                           *
 *  UnaryOperationExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for UnaryOperationExpression objects that exposes        *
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
    public partial class UnaryOperationExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, UnaryOperationExpressionWrapper.OperandDummyType>
    {
        private Build.UnaryOperationExpression _unaryoperationexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return UnaryOperationExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.UnaryOperationExpression UnaryOperationExpression
        {
            get { return _unaryoperationexpression; }
        }
        public UnaryOperationExpressionWrapper(Build.UnaryOperationExpression __unaryoperationexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__unaryoperationexpression == null) { throw new ArgumentNullException("__unaryoperationexpression"); }
            _unaryoperationexpression = __unaryoperationexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public UnaryOperationExpressionWrapper()
        {
        }


        public virtual Expression Operand
        {
            get { return UnaryOperationExpression.Operand; }
            set
            {
                if (UnaryOperationExpression.Operand != value)
                {
                    UnaryOperationExpression.Operand = value;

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
        Expression IPropertyRep<Expression, UnaryOperationExpressionWrapper.OperandDummyType>.Property
        {
            get { return Operand; }
            set { Operand = value; }
        }
        private PropertyRepWrapper<Expression, UnaryOperationExpressionWrapper.OperandDummyType> _operandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _operandNode = GetNewTreeNode("Operand");
            _operandRepWrapper = new PropertyRepWrapper<Expression, UnaryOperationExpressionWrapper.OperandDummyType>(this);
            _operandNode.Tag = _operandRepWrapper;
            parentNode.Nodes.Add(_operandNode);

        }
    }
}



