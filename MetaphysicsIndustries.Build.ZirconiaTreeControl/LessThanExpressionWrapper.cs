
/*****************************************************************************
 *                                                                           *
 *  LessThanExpressionWrapper.cs                                             *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LessThanExpression objects that exposes useful       *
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
    public partial class LessThanExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, LessThanExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, LessThanExpressionWrapper.RightOperandDummyType>
    {
        private Build.LessThanExpression _lessthanexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LessThanExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LessThanExpression LessThanExpression
        {
            get { return _lessthanexpression; }
        }
        public LessThanExpressionWrapper(Build.LessThanExpression __lessthanexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__lessthanexpression == null) { throw new ArgumentNullException("__lessthanexpression"); }
            _lessthanexpression = __lessthanexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LessThanExpressionWrapper()
        {
            _lessthanexpression = new Build.LessThanExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return LessThanExpression.LeftOperand; }
            set
            {
                if (LessThanExpression.LeftOperand != value)
                {
                    LessThanExpression.LeftOperand = value;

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
            get { return LessThanExpression.RightOperand; }
            set
            {
                if (LessThanExpression.RightOperand != value)
                {
                    LessThanExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, LessThanExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, LessThanExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, LessThanExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, LessThanExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, LessThanExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, LessThanExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



