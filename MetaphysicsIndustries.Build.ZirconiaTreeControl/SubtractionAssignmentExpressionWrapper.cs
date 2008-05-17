
/*****************************************************************************
 *                                                                           *
 *  SubtractionAssignmentExpressionWrapper.cs                                *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for SubtractionAssignmentExpression objects that         *
 *    exposes useful properties to the component model and the Property      *
 *    Browser window.                                                        *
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
    public partial class SubtractionAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, SubtractionAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, SubtractionAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.SubtractionAssignmentExpression _subtractionassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return SubtractionAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.SubtractionAssignmentExpression SubtractionAssignmentExpression
        {
            get { return _subtractionassignmentexpression; }
        }
        public SubtractionAssignmentExpressionWrapper(Build.SubtractionAssignmentExpression __subtractionassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__subtractionassignmentexpression == null) { throw new ArgumentNullException("__subtractionassignmentexpression"); }
            _subtractionassignmentexpression = __subtractionassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public SubtractionAssignmentExpressionWrapper()
        {
            _subtractionassignmentexpression = new Build.SubtractionAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return SubtractionAssignmentExpression.LeftOperand; }
            set
            {
                if (SubtractionAssignmentExpression.LeftOperand != value)
                {
                    SubtractionAssignmentExpression.LeftOperand = value;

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
            get { return SubtractionAssignmentExpression.RightOperand; }
            set
            {
                if (SubtractionAssignmentExpression.RightOperand != value)
                {
                    SubtractionAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, SubtractionAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, SubtractionAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, SubtractionAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, SubtractionAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, SubtractionAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, SubtractionAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



