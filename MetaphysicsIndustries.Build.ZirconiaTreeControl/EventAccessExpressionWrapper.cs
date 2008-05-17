
/*****************************************************************************
 *                                                                           *
 *  EventAccessExpressionWrapper.cs                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for EventAccessExpression objects that exposes useful    *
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
    public partial class EventAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, EventAccessExpressionWrapper.ValueDummyType>,
        IPropertyRep<Event, EventAccessExpressionWrapper.MemberEventDummyType>
    {
        private Build.EventAccessExpression _eventaccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return EventAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.EventAccessExpression EventAccessExpression
        {
            get { return _eventaccessexpression; }
        }
        public EventAccessExpressionWrapper(Build.EventAccessExpression __eventaccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__eventaccessexpression == null) { throw new ArgumentNullException("__eventaccessexpression"); }
            _eventaccessexpression = __eventaccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Value = _eventaccessexpression.Value;
            MemberEvent = _eventaccessexpression.MemberEvent;
        }
        public EventAccessExpressionWrapper()
        {
            _eventaccessexpression = new Build.EventAccessExpression();
        }


        public virtual Expression Value
        {
            get { return EventAccessExpression.Value; }
            set
            {
                if (EventAccessExpression.Value != value)
                {
                    EventAccessExpression.Value = value;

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

        public virtual Event MemberEvent
        {
            get { return EventAccessExpression.MemberEvent; }
            set
            {
                if (EventAccessExpression.MemberEvent != value)
                {
                    EventAccessExpression.MemberEvent = value;

                    OnMemberEventChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnMemberEventChanged(EventArgs e)
        {
            if (MemberEventChanged != null)
            {
                MemberEventChanged(this, e);
            }
        }
        public virtual event EventHandler MemberEventChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, EventAccessExpressionWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, EventAccessExpressionWrapper.ValueDummyType> _valueRepWrapper;

        private TreeNode _memberEventNode;
        public TreeNode MemberEventNode
        {
            get { return _memberEventNode; }
        }
        public class MemberEventDummyType { }
        Event IPropertyRep<Event, EventAccessExpressionWrapper.MemberEventDummyType>.Property
        {
            get { return MemberEvent; }
            set { MemberEvent = value; }
        }
        private PropertyRepWrapper<Event, EventAccessExpressionWrapper.MemberEventDummyType> _memberEventRepWrapper;
        public string GetMemberEventNodeText()
        {
            if (MemberEvent == null)
            {
                return "MemberEvent";
            }
            else
            {
                return "MemberEvent: " + MemberEvent.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            _valueRepWrapper = new PropertyRepWrapper<Expression, EventAccessExpressionWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

            _memberEventNode = GetNewTreeNode(GetMemberEventNodeText());
            _memberEventRepWrapper = new PropertyRepWrapper<Event, EventAccessExpressionWrapper.MemberEventDummyType>(this);
            _memberEventNode.Tag = _memberEventRepWrapper;
            parentNode.Nodes.Add(_memberEventNode);

        }
    }
}



