
/*****************************************************************************
 *                                                                           *
 *  BitwiseXorExpressionWrapper.cs                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseXorExpression objects that exposes useful     *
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
    public partial class BitwiseXorExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseXorExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitwiseXorExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitwiseXorExpression _bitwisexorexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseXorExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseXorExpression BitwiseXorExpression
        {
            get { return _bitwisexorexpression; }
        }
        public BitwiseXorExpressionWrapper(Build.BitwiseXorExpression __bitwisexorexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwisexorexpression == null) { throw new ArgumentNullException("__bitwisexorexpression"); }
            _bitwisexorexpression = __bitwisexorexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseXorExpressionWrapper()
        {
            _bitwisexorexpression = new Build.BitwiseXorExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitwiseXorExpression.LeftOperand; }
            set
            {
                if (BitwiseXorExpression.LeftOperand != value)
                {
                    BitwiseXorExpression.LeftOperand = value;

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
            get { return BitwiseXorExpression.RightOperand; }
            set
            {
                if (BitwiseXorExpression.RightOperand != value)
                {
                    BitwiseXorExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitwiseXorExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseXorExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitwiseXorExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseXorExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseXorExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseXorExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



