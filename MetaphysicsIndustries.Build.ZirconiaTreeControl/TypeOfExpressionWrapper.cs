
/*****************************************************************************
 *                                                                           *
 *  TypeOfExpressionWrapper.cs                                               *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for TypeOfExpression objects that exposes useful         *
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
    public partial class TypeOfExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, TypeOfExpressionWrapper.OperandDummyType>
    {
        private Build.TypeOfExpression _typeofexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return TypeOfExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.TypeOfExpression TypeOfExpression
        {
            get { return _typeofexpression; }
        }
        public TypeOfExpressionWrapper(Build.TypeOfExpression __typeofexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__typeofexpression == null) { throw new ArgumentNullException("__typeofexpression"); }
            _typeofexpression = __typeofexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public TypeOfExpressionWrapper()
        {
            _typeofexpression = new Build.TypeOfExpression();
        }


        public virtual Expression Operand
        {
            get { return TypeOfExpression.Operand; }
            set
            {
                if (TypeOfExpression.Operand != value)
                {
                    TypeOfExpression.Operand = value;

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
        Expression IPropertyRep<Expression, TypeOfExpressionWrapper.OperandDummyType>.Property
        {
            get { return Operand; }
            set { Operand = value; }
        }
        private PropertyRepWrapper<Expression, TypeOfExpressionWrapper.OperandDummyType> _operandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _operandNode = GetNewTreeNode("Operand");
            _operandRepWrapper = new PropertyRepWrapper<Expression, TypeOfExpressionWrapper.OperandDummyType>(this);
            _operandNode.Tag = _operandRepWrapper;
            parentNode.Nodes.Add(_operandNode);

        }
    }
}



