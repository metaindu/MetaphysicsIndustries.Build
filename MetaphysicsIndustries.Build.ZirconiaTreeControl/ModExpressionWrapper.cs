
/*****************************************************************************
 *                                                                           *
 *  ModExpressionWrapper.cs                                                  *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ModExpression objects that exposes useful            *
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
    public partial class ModExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, ModExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, ModExpressionWrapper.RightOperandDummyType>
    {
        private Build.ModExpression _modexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ModExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.ModExpression ModExpression
        {
            get { return _modexpression; }
        }
        public ModExpressionWrapper(Build.ModExpression __modexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__modexpression == null) { throw new ArgumentNullException("__modexpression"); }
            _modexpression = __modexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ModExpressionWrapper()
        {
            _modexpression = new Build.ModExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return ModExpression.LeftOperand; }
            set
            {
                if (ModExpression.LeftOperand != value)
                {
                    ModExpression.LeftOperand = value;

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
            get { return ModExpression.RightOperand; }
            set
            {
                if (ModExpression.RightOperand != value)
                {
                    ModExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, ModExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, ModExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, ModExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, ModExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, ModExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, ModExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



