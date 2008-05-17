
/*****************************************************************************
 *                                                                           *
 *  AdditionExpressionWrapper.cs                                             *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for AdditionExpression objects that exposes useful       *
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
    public partial class AdditionExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, AdditionExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, AdditionExpressionWrapper.RightOperandDummyType>
    {
        private Build.AdditionExpression _additionexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return AdditionExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.AdditionExpression AdditionExpression
        {
            get { return _additionexpression; }
        }
        public AdditionExpressionWrapper(Build.AdditionExpression __additionexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__additionexpression == null) { throw new ArgumentNullException("__additionexpression"); }
            _additionexpression = __additionexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public AdditionExpressionWrapper()
        {
            _additionexpression = new Build.AdditionExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return AdditionExpression.LeftOperand; }
            set
            {
                if (AdditionExpression.LeftOperand != value)
                {
                    AdditionExpression.LeftOperand = value;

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
            get { return AdditionExpression.RightOperand; }
            set
            {
                if (AdditionExpression.RightOperand != value)
                {
                    AdditionExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, AdditionExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, AdditionExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, AdditionExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, AdditionExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, AdditionExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, AdditionExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



