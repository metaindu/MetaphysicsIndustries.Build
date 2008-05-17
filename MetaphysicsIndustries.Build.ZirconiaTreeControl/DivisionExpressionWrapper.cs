
/*****************************************************************************
 *                                                                           *
 *  DivisionExpressionWrapper.cs                                             *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for DivisionExpression objects that exposes useful       *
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
    public partial class DivisionExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, DivisionExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, DivisionExpressionWrapper.RightOperandDummyType>
    {
        private Build.DivisionExpression _divisionexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return DivisionExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.DivisionExpression DivisionExpression
        {
            get { return _divisionexpression; }
        }
        public DivisionExpressionWrapper(Build.DivisionExpression __divisionexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__divisionexpression == null) { throw new ArgumentNullException("__divisionexpression"); }
            _divisionexpression = __divisionexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DivisionExpressionWrapper()
        {
            _divisionexpression = new Build.DivisionExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return DivisionExpression.LeftOperand; }
            set
            {
                if (DivisionExpression.LeftOperand != value)
                {
                    DivisionExpression.LeftOperand = value;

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
            get { return DivisionExpression.RightOperand; }
            set
            {
                if (DivisionExpression.RightOperand != value)
                {
                    DivisionExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, DivisionExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, DivisionExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, DivisionExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, DivisionExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, DivisionExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, DivisionExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



