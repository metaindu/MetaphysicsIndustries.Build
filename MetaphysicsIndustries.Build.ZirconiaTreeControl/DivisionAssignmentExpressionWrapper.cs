
/*****************************************************************************
 *                                                                           *
 *  DivisionAssignmentExpressionWrapper.cs                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for DivisionAssignmentExpression objects that exposes    *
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
    public partial class DivisionAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, DivisionAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, DivisionAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.DivisionAssignmentExpression _divisionassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return DivisionAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.DivisionAssignmentExpression DivisionAssignmentExpression
        {
            get { return _divisionassignmentexpression; }
        }
        public DivisionAssignmentExpressionWrapper(Build.DivisionAssignmentExpression __divisionassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__divisionassignmentexpression == null) { throw new ArgumentNullException("__divisionassignmentexpression"); }
            _divisionassignmentexpression = __divisionassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DivisionAssignmentExpressionWrapper()
        {
            _divisionassignmentexpression = new Build.DivisionAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return DivisionAssignmentExpression.LeftOperand; }
            set
            {
                if (DivisionAssignmentExpression.LeftOperand != value)
                {
                    DivisionAssignmentExpression.LeftOperand = value;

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
            get { return DivisionAssignmentExpression.RightOperand; }
            set
            {
                if (DivisionAssignmentExpression.RightOperand != value)
                {
                    DivisionAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, DivisionAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, DivisionAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, DivisionAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, DivisionAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, DivisionAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, DivisionAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



