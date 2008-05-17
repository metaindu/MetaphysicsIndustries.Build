
/*****************************************************************************
 *                                                                           *
 *  BitwiseXorAssignmentExpressionWrapper.cs                                 *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitwiseXorAssignmentExpression objects that          *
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
    public partial class BitwiseXorAssignmentExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitwiseXorAssignmentExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitwiseXorAssignmentExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitwiseXorAssignmentExpression _bitwisexorassignmentexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitwiseXorAssignmentExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitwiseXorAssignmentExpression BitwiseXorAssignmentExpression
        {
            get { return _bitwisexorassignmentexpression; }
        }
        public BitwiseXorAssignmentExpressionWrapper(Build.BitwiseXorAssignmentExpression __bitwisexorassignmentexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitwisexorassignmentexpression == null) { throw new ArgumentNullException("__bitwisexorassignmentexpression"); }
            _bitwisexorassignmentexpression = __bitwisexorassignmentexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitwiseXorAssignmentExpressionWrapper()
        {
            _bitwisexorassignmentexpression = new Build.BitwiseXorAssignmentExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitwiseXorAssignmentExpression.LeftOperand; }
            set
            {
                if (BitwiseXorAssignmentExpression.LeftOperand != value)
                {
                    BitwiseXorAssignmentExpression.LeftOperand = value;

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
            get { return BitwiseXorAssignmentExpression.RightOperand; }
            set
            {
                if (BitwiseXorAssignmentExpression.RightOperand != value)
                {
                    BitwiseXorAssignmentExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitwiseXorAssignmentExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseXorAssignmentExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitwiseXorAssignmentExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitwiseXorAssignmentExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseXorAssignmentExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitwiseXorAssignmentExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



