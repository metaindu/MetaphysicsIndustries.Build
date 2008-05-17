
/*****************************************************************************
 *                                                                           *
 *  SubtractionExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for SubtractionExpression objects that exposes useful    *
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
    public partial class SubtractionExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, SubtractionExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, SubtractionExpressionWrapper.RightOperandDummyType>
    {
        private Build.SubtractionExpression _subtractionexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return SubtractionExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.SubtractionExpression SubtractionExpression
        {
            get { return _subtractionexpression; }
        }
        public SubtractionExpressionWrapper(Build.SubtractionExpression __subtractionexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__subtractionexpression == null) { throw new ArgumentNullException("__subtractionexpression"); }
            _subtractionexpression = __subtractionexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public SubtractionExpressionWrapper()
        {
            _subtractionexpression = new Build.SubtractionExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return SubtractionExpression.LeftOperand; }
            set
            {
                if (SubtractionExpression.LeftOperand != value)
                {
                    SubtractionExpression.LeftOperand = value;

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
            get { return SubtractionExpression.RightOperand; }
            set
            {
                if (SubtractionExpression.RightOperand != value)
                {
                    SubtractionExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, SubtractionExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, SubtractionExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, SubtractionExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, SubtractionExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, SubtractionExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, SubtractionExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



