
/*****************************************************************************
 *                                                                           *
 *  EqualExpressionWrapper.cs                                                *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for EqualExpression objects that exposes useful          *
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
    public partial class EqualExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, EqualExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, EqualExpressionWrapper.RightOperandDummyType>
    {
        private Build.EqualExpression _equalexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return EqualExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.EqualExpression EqualExpression
        {
            get { return _equalexpression; }
        }
        public EqualExpressionWrapper(Build.EqualExpression __equalexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__equalexpression == null) { throw new ArgumentNullException("__equalexpression"); }
            _equalexpression = __equalexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public EqualExpressionWrapper()
        {
            _equalexpression = new Build.EqualExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return EqualExpression.LeftOperand; }
            set
            {
                if (EqualExpression.LeftOperand != value)
                {
                    EqualExpression.LeftOperand = value;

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
            get { return EqualExpression.RightOperand; }
            set
            {
                if (EqualExpression.RightOperand != value)
                {
                    EqualExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, EqualExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, EqualExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, EqualExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, EqualExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, EqualExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, EqualExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



