
/*****************************************************************************
 *                                                                           *
 *  AdditionAssignmentExpressionWrapper.cs                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for AdditionAssignmentExpression objects that exposes    *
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
    public partial class AdditionAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, AdditionAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, AdditionAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.AdditionAssignmentExpression _additionassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return AdditionAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.AdditionAssignmentExpression AdditionAssignmentExpression
        {
            get { return _additionassignmentexpression; }
        }
        public AdditionAssignmentExpressionWrapper(Build.AdditionAssignmentExpression __additionassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__additionassignmentexpression == null) { throw new ArgumentNullException("__additionassignmentexpression"); }
            _additionassignmentexpression = __additionassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public AdditionAssignmentExpressionWrapper()
        {
            _additionassignmentexpression = new Build.AdditionAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return AdditionAssignmentExpression.LeftOperand; }
            set
            {
                if (AdditionAssignmentExpression.LeftOperand != value)
                {
                    AdditionAssignmentExpression.LeftOperand = value;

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
            get { return AdditionAssignmentExpression.RightOperand; }
            set
            {
                if (AdditionAssignmentExpression.RightOperand != value)
                {
                    AdditionAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, AdditionAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, AdditionAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, AdditionAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, AdditionAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, AdditionAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, AdditionAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



