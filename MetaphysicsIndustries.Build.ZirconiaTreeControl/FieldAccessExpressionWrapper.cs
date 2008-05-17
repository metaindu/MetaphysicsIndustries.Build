
/*****************************************************************************
 *                                                                           *
 *  FieldAccessExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for FieldAccessExpression objects that exposes useful    *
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
    public partial class FieldAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, FieldAccessExpressionWrapper.ValueDummyType>,
        IPropertyRep<Field, FieldAccessExpressionWrapper.MemberFieldDummyType>
    {
        private Build.FieldAccessExpression _fieldaccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return FieldAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.FieldAccessExpression FieldAccessExpression
        {
            get { return _fieldaccessexpression; }
        }
        public FieldAccessExpressionWrapper(Build.FieldAccessExpression __fieldaccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__fieldaccessexpression == null) { throw new ArgumentNullException("__fieldaccessexpression"); }
            _fieldaccessexpression = __fieldaccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Value = _fieldaccessexpression.Value;
            MemberField = _fieldaccessexpression.MemberField;
        }
        public FieldAccessExpressionWrapper()
        {
            _fieldaccessexpression = new Build.FieldAccessExpression();
        }


        public virtual Expression Value
        {
            get { return FieldAccessExpression.Value; }
            set
            {
                if (FieldAccessExpression.Value != value)
                {
                    FieldAccessExpression.Value = value;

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

        public virtual Field MemberField
        {
            get { return FieldAccessExpression.MemberField; }
            set
            {
                if (FieldAccessExpression.MemberField != value)
                {
                    FieldAccessExpression.MemberField = value;

                    OnMemberFieldChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnMemberFieldChanged(EventArgs e)
        {
            if (MemberFieldChanged != null)
            {
                MemberFieldChanged(this, e);
            }
        }
        public virtual event EventHandler MemberFieldChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, FieldAccessExpressionWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, FieldAccessExpressionWrapper.ValueDummyType> _valueRepWrapper;

        private TreeNode _memberFieldNode;
        public TreeNode MemberFieldNode
        {
            get { return _memberFieldNode; }
        }
        public class MemberFieldDummyType { }
        Field IPropertyRep<Field, FieldAccessExpressionWrapper.MemberFieldDummyType>.Property
        {
            get { return MemberField; }
            set { MemberField = value; }
        }
        private PropertyRepWrapper<Field, FieldAccessExpressionWrapper.MemberFieldDummyType> _memberFieldRepWrapper;
        public string GetMemberFieldNodeText()
        {
            if (MemberField == null)
            {
                return "MemberField";
            }
            else
            {
                return "MemberField: " + MemberField.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            _valueRepWrapper = new PropertyRepWrapper<Expression, FieldAccessExpressionWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

            _memberFieldNode = GetNewTreeNode(GetMemberFieldNodeText());
            _memberFieldRepWrapper = new PropertyRepWrapper<Field, FieldAccessExpressionWrapper.MemberFieldDummyType>(this);
            _memberFieldNode.Tag = _memberFieldRepWrapper;
            parentNode.Nodes.Add(_memberFieldNode);

        }
    }
}



