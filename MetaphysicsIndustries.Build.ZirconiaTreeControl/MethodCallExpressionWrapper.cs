
/*****************************************************************************
 *                                                                           *
 *  MethodCallExpressionWrapper.cs                                           *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for MethodCallExpression objects that exposes useful     *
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
    public partial class MethodCallExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, MethodCallExpressionWrapper.ValueDummyType>,
        IPropertyRep<Method, MethodCallExpressionWrapper.MemberMethodDummyType>
    {
        private Build.MethodCallExpression _methodcallexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return MethodCallExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.MethodCallExpression MethodCallExpression
        {
            get { return _methodcallexpression; }
        }
        public MethodCallExpressionWrapper(Build.MethodCallExpression __methodcallexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__methodcallexpression == null) { throw new ArgumentNullException("__methodcallexpression"); }
            _methodcallexpression = __methodcallexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Value = _methodcallexpression.Value;
            MemberMethod = _methodcallexpression.MemberMethod;
        }
        public MethodCallExpressionWrapper()
        {
            _methodcallexpression = new Build.MethodCallExpression();
        }


        public virtual Expression Value
        {
            get { return MethodCallExpression.Value; }
            set
            {
                if (MethodCallExpression.Value != value)
                {
                    MethodCallExpression.Value = value;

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

        public virtual Method MemberMethod
        {
            get { return MethodCallExpression.MemberMethod; }
            set
            {
                if (MethodCallExpression.MemberMethod != value)
                {
                    MethodCallExpression.MemberMethod = value;

                    OnMemberMethodChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnMemberMethodChanged(EventArgs e)
        {
            if (MemberMethodChanged != null)
            {
                MemberMethodChanged(this, e);
            }
        }
        public virtual event EventHandler MemberMethodChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, MethodCallExpressionWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, MethodCallExpressionWrapper.ValueDummyType> _valueRepWrapper;

        private TreeNode _memberMethodNode;
        public TreeNode MemberMethodNode
        {
            get { return _memberMethodNode; }
        }
        public class MemberMethodDummyType { }
        Method IPropertyRep<Method, MethodCallExpressionWrapper.MemberMethodDummyType>.Property
        {
            get { return MemberMethod; }
            set { MemberMethod = value; }
        }
        private PropertyRepWrapper<Method, MethodCallExpressionWrapper.MemberMethodDummyType> _memberMethodRepWrapper;
        public string GetMemberMethodNodeText()
        {
            if (MemberMethod == null)
            {
                return "MemberMethod";
            }
            else
            {
                return "MemberMethod: " + MemberMethod.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            if (nodeImageIndexes != null) { _valueNode.ImageIndex = nodeImageIndexes[NodeType.ExtraNode]; }
            _valueRepWrapper = new PropertyRepWrapper<Expression, MethodCallExpressionWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

            _memberMethodNode = GetNewTreeNode(GetMemberMethodNodeText());
            if (nodeImageIndexes != null) { _memberMethodNode.ImageIndex = nodeImageIndexes[NodeType.ExtraNode]; }
            _memberMethodRepWrapper = new PropertyRepWrapper<Method, MethodCallExpressionWrapper.MemberMethodDummyType>(this);
            _memberMethodNode.Tag = _memberMethodRepWrapper;
            parentNode.Nodes.Add(_memberMethodNode);

        }
    }
}



