
/*****************************************************************************
 *                                                                           *
 *  ArrayElementAccessExpressionWrapper.cs                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ArrayElementAccessExpression objects that exposes    *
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
    public partial class ArrayElementAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, ArrayElementAccessExpressionWrapper.ValueDummyType>,
        IPropertyRep<Expression, ArrayElementAccessExpressionWrapper.IndexDummyType>
    {
        private Build.ArrayElementAccessExpression _arrayelementaccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ArrayElementAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.ArrayElementAccessExpression ArrayElementAccessExpression
        {
            get { return _arrayelementaccessexpression; }
        }
        public ArrayElementAccessExpressionWrapper(Build.ArrayElementAccessExpression __arrayelementaccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__arrayelementaccessexpression == null) { throw new ArgumentNullException("__arrayelementaccessexpression"); }
            _arrayelementaccessexpression = __arrayelementaccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ArrayElementAccessExpressionWrapper()
        {
            _arrayelementaccessexpression = new Build.ArrayElementAccessExpression();
        }


        public virtual Expression Value
        {
            get { return ArrayElementAccessExpression.Value; }
            set
            {
                if (ArrayElementAccessExpression.Value != value)
                {
                    ArrayElementAccessExpression.Value = value;

                    OnValueChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnValueChanged(EventArgs e)
        {
            if (ValueChanged != null)
            {
                ValueChanged(this, e);
            }
        }
        public virtual event EventHandler ValueChanged;

        public virtual Expression Index
        {
            get { return ArrayElementAccessExpression.Index; }
            set
            {
                if (ArrayElementAccessExpression.Index != value)
                {
                    ArrayElementAccessExpression.Index = value;

                    OnIndexChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIndexChanged(EventArgs e)
        {
            if (IndexChanged != null)
            {
                IndexChanged(this, e);
            }
        }
        public virtual event EventHandler IndexChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, ArrayElementAccessExpressionWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, ArrayElementAccessExpressionWrapper.ValueDummyType> _valueRepWrapper;

        private TreeNode _indexNode;
        public TreeNode IndexNode
        {
            get { return _indexNode; }
        }
        public class IndexDummyType { }
        Expression IPropertyRep<Expression, ArrayElementAccessExpressionWrapper.IndexDummyType>.Property
        {
            get { return Index; }
            set { Index = value; }
        }
        private PropertyRepWrapper<Expression, ArrayElementAccessExpressionWrapper.IndexDummyType> _indexRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            _valueRepWrapper = new PropertyRepWrapper<Expression, ArrayElementAccessExpressionWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

            _indexNode = GetNewTreeNode("Index");
            _indexRepWrapper = new PropertyRepWrapper<Expression, ArrayElementAccessExpressionWrapper.IndexDummyType>(this);
            _indexNode.Tag = _indexRepWrapper;
            parentNode.Nodes.Add(_indexNode);

        }
    }
}



