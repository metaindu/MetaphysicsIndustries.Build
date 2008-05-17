
/*****************************************************************************
 *                                                                           *
 *  PropertyAccessExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for PropertyAccessExpression objects that exposes        *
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
    public partial class PropertyAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, PropertyAccessExpressionWrapper.ValueDummyType>,
        IPropertyRep<Property, PropertyAccessExpressionWrapper.MemberPropertyDummyType>
    {
        private Build.PropertyAccessExpression _propertyaccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return PropertyAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.PropertyAccessExpression PropertyAccessExpression
        {
            get { return _propertyaccessexpression; }
        }
        public PropertyAccessExpressionWrapper(Build.PropertyAccessExpression __propertyaccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__propertyaccessexpression == null) { throw new ArgumentNullException("__propertyaccessexpression"); }
            _propertyaccessexpression = __propertyaccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Value = _propertyaccessexpression.Value;
            MemberProperty = _propertyaccessexpression.MemberProperty;
        }
        public PropertyAccessExpressionWrapper()
        {
            _propertyaccessexpression = new Build.PropertyAccessExpression();
        }


        public virtual Expression Value
        {
            get { return PropertyAccessExpression.Value; }
            set
            {
                if (PropertyAccessExpression.Value != value)
                {
                    PropertyAccessExpression.Value = value;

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

        public virtual Property MemberProperty
        {
            get { return PropertyAccessExpression.MemberProperty; }
            set
            {
                if (PropertyAccessExpression.MemberProperty != value)
                {
                    PropertyAccessExpression.MemberProperty = value;

                    OnMemberPropertyChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnMemberPropertyChanged(EventArgs e)
        {
            if (MemberPropertyChanged != null)
            {
                MemberPropertyChanged(this, e);
            }
        }
        public virtual event EventHandler MemberPropertyChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, PropertyAccessExpressionWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, PropertyAccessExpressionWrapper.ValueDummyType> _valueRepWrapper;

        private TreeNode _memberPropertyNode;
        public TreeNode MemberPropertyNode
        {
            get { return _memberPropertyNode; }
        }
        public class MemberPropertyDummyType { }
        Property IPropertyRep<Property, PropertyAccessExpressionWrapper.MemberPropertyDummyType>.Property
        {
            get { return MemberProperty; }
            set { MemberProperty = value; }
        }
        private PropertyRepWrapper<Property, PropertyAccessExpressionWrapper.MemberPropertyDummyType> _memberPropertyRepWrapper;
        public string GetMemberPropertyNodeText()
        {
            if (MemberProperty == null)
            {
                return "MemberProperty";
            }
            else
            {
                return "MemberProperty: " + MemberProperty.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            _valueRepWrapper = new PropertyRepWrapper<Expression, PropertyAccessExpressionWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

            _memberPropertyNode = GetNewTreeNode(GetMemberPropertyNodeText());
            _memberPropertyRepWrapper = new PropertyRepWrapper<Property, PropertyAccessExpressionWrapper.MemberPropertyDummyType>(this);
            _memberPropertyNode.Tag = _memberPropertyRepWrapper;
            parentNode.Nodes.Add(_memberPropertyNode);

        }
    }
}



