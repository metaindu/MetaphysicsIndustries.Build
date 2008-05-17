
/*****************************************************************************
 *                                                                           *
 *  BitshiftLeftExpressionWrapper.cs                                         *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for BitshiftLeftExpression objects that exposes useful   *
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
    public partial class BitshiftLeftExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, BitshiftLeftExpressionWrapper.LeftOperandDummyType>,
        IPropertyRep<Expression, BitshiftLeftExpressionWrapper.RightOperandDummyType>
    {
        private Build.BitshiftLeftExpression _bitshiftleftexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return BitshiftLeftExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.BitshiftLeftExpression BitshiftLeftExpression
        {
            get { return _bitshiftleftexpression; }
        }
        public BitshiftLeftExpressionWrapper(Build.BitshiftLeftExpression __bitshiftleftexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__bitshiftleftexpression == null) { throw new ArgumentNullException("__bitshiftleftexpression"); }
            _bitshiftleftexpression = __bitshiftleftexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public BitshiftLeftExpressionWrapper()
        {
            _bitshiftleftexpression = new Build.BitshiftLeftExpression();
        }


        public virtual Expression LeftOperand
        {
            get { return BitshiftLeftExpression.LeftOperand; }
            set
            {
                if (BitshiftLeftExpression.LeftOperand != value)
                {
                    BitshiftLeftExpression.LeftOperand = value;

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
            get { return BitshiftLeftExpression.RightOperand; }
            set
            {
                if (BitshiftLeftExpression.RightOperand != value)
                {
                    BitshiftLeftExpression.RightOperand = value;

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
        Expression IPropertyRep<Expression, BitshiftLeftExpressionWrapper.LeftOperandDummyType>.Property
        {
            get { return LeftOperand; }
            set { LeftOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftLeftExpressionWrapper.LeftOperandDummyType> _leftOperandRepWrapper;

        private TreeNode _rightOperandNode;
        public TreeNode RightOperandNode
        {
            get { return _rightOperandNode; }
        }
        public class RightOperandDummyType { }
        Expression IPropertyRep<Expression, BitshiftLeftExpressionWrapper.RightOperandDummyType>.Property
        {
            get { return RightOperand; }
            set { RightOperand = value; }
        }
        private PropertyRepWrapper<Expression, BitshiftLeftExpressionWrapper.RightOperandDummyType> _rightOperandRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _leftOperandNode = GetNewTreeNode("LeftOperand");
            _leftOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftLeftExpressionWrapper.LeftOperandDummyType>(this);
            _leftOperandNode.Tag = _leftOperandRepWrapper;
            parentNode.Nodes.Add(_leftOperandNode);

            _rightOperandNode = GetNewTreeNode("RightOperand");
            _rightOperandRepWrapper = new PropertyRepWrapper<Expression, BitshiftLeftExpressionWrapper.RightOperandDummyType>(this);
            _rightOperandNode.Tag = _rightOperandRepWrapper;
            parentNode.Nodes.Add(_rightOperandNode);

        }
    }
}



