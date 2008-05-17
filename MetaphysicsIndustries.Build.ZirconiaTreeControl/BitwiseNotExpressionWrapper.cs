
/*****************************************************************************
 *                                                                           *
 *  BitwiseNotExpressionWrapper.cs                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseNotExpression objects that exposes useful     *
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
    public partial class BitwiseNotExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseNotExpressionWrapper.OperandDummyType>
    {
        private Build.BitwiseNotExpression _bitwisenotexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseNotExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseNotExpression BitwiseNotExpression
        {
            get { return _bitwisenotexpression; }
        }
        public BitwiseNotExpressionWrapper(Build.BitwiseNotExpression __bitwisenotexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwisenotexpression == null) { throw new ArgumentNullException("__bitwisenotexpression"); }
            _bitwisenotexpression = __bitwisenotexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseNotExpressionWrapper()
        {
            _bitwisenotexpression = new Build.BitwiseNotExpression();
        }


        public virtual Expression Operand
        {
            get { return BitwiseNotExpression.Operand; }
            set
            {
                if (BitwiseNotExpression.Operand != value)
                {
                    BitwiseNotExpression.Operand = value;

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
        Expression IPropertyRep<Expression, BitwiseNotExpressionWrapper.OperandDummyType>.Property
        {
            get { return Operand; }
            set { Operand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseNotExpressionWrapper.OperandDummyType> _operandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _operandNode = GetNewTreeNode("Operand");
            _operandRepWrapper = new PropertyRepWrapper<Expression, BitwiseNotExpressionWrapper.OperandDummyType>(this);
            _operandNode.Tag = _operandRepWrapper;
            parentNode.Nodes.Add(_operandNode);

        }
    }
}



