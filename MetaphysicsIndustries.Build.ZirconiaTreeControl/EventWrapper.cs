
/*****************************************************************************
 *                                                                           *
 *  EventWrapper.cs                                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Event objects that exposes useful properties to      *
 *    the component model and the Property Browser window.                   *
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
    public partial class EventWrapper : ObjectWrapper
    {
        private Build.Event _event;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Event; }
        }
        [BrowsableAttribute(false)]
        public Build.Event Event
        {
            get { return _event; }
        }
        public EventWrapper(Build.Event __event, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__event == null) { throw new ArgumentNullException("__event"); }
            _event = __event;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public EventWrapper()
        {
            _event = new Build.Event();
        }


        public virtual bool IsStatic
        {
            get { return Event.IsStatic; }
            set
            {
                if (Event.IsStatic != value)
                {
                    Event.IsStatic = value;

                    OnIsStaticChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsStaticChanged(EventArgs e)
        {
            if (IsStaticChanged != null)
            {
                IsStaticChanged(this, e);
            }
        }
        public virtual event EventHandler IsStaticChanged;

        public virtual bool IsVirtual
        {
            get { return Event.IsVirtual; }
            set
            {
                if (Event.IsVirtual != value)
                {
                    Event.IsVirtual = value;

                    OnIsVirtualChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsVirtualChanged(EventArgs e)
        {
            if (IsVirtualChanged != null)
            {
                IsVirtualChanged(this, e);
            }
        }
        public virtual event EventHandler IsVirtualChanged;

        public virtual bool HasRemoveAccessor
        {
            get { return Event.RemoveAccessor != null; }
            set
            {
                if ((Event.RemoveAccessor != null) == value)
                {
                    Event.RemoveAccessor = RemoveAccessorCache;

                    OnHasRemoveAccessorChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnHasRemoveAccessorChanged(EventArgs e)
        {
            if (HasRemoveAccessorChanged != null)
            {
                HasRemoveAccessorChanged(this, e);
            }
        }
        public virtual event EventHandler HasRemoveAccessorChanged;

        public virtual bool HasAddAccessor
        {
            get { return Event.AddAccessor != null; }
            set
            {
                if ((Event.AddAccessor != null) == value)
                {
                    Event.AddAccessor = AddAccessorCache;

                    OnHasAddAccessorChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnHasAddAccessorChanged(EventArgs e)
        {
            if (HasAddAccessorChanged != null)
            {
                HasAddAccessorChanged(this, e);
            }
        }
        public virtual event EventHandler HasAddAccessorChanged;

        public virtual MemberAccessibility Accessibility
        {
            get { return Event.Accessibility; }
            set
            {
                if (Event.Accessibility != value)
                {
                    Event.Accessibility = value;

                    OnAccessibilityChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnAccessibilityChanged(EventArgs e)
        {
            if (AccessibilityChanged != null)
            {
                AccessibilityChanged(this, e);
            }
        }
        public virtual event EventHandler AccessibilityChanged;

        private EventAccessor _raiseaccessorcache;
        protected EventAccessor RaiseAccessorCache
        {
            get
            {
                if (_raiseaccessorcache == null) { _raiseaccessorcache = Event.RaiseAccessor; }
                if (_raiseaccessorcache == null) { _raiseaccessorcache = new EventAccessor(); }
                return _raiseaccessorcache;
            }
            set { _raiseaccessorcache = value; }
        }

        private Build.Type _eventtype;
        public virtual Build.Type EventType
        {
            get
            {
                if (_eventtype == null)
                {
                    if (Event.EventType is Build.Type)
                    {
                        _eventtype = (Event.EventType as Build.Type);
                    }
                    else
                    {
                        _eventtype = new TypeOfType(Event.EventType);
                    }
                }
                
                return _eventtype;
            }
            set
            {
                if (_eventtype != value || Event.EventType != value/*.InternalType*/)
                {
                    _eventtype = value;
                    Event.EventType = value/*.InternalType*/;

                    OnEventTypeChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnEventTypeChanged(EventArgs e)
        {
            if (EventTypeChanged != null)
            {
                EventTypeChanged(this, e);
            }
        }
        public virtual event EventHandler EventTypeChanged;

        private EventAccessor _addaccessorcache;
        protected EventAccessor AddAccessorCache
        {
            get
            {
                if (_addaccessorcache == null) { _addaccessorcache = Event.AddAccessor; }
                if (_addaccessorcache == null) { _addaccessorcache = new EventAccessor(); }
                return _addaccessorcache;
            }
            set { _addaccessorcache = value; }
        }

        private EventAccessor _removeaccessorcache;
        protected EventAccessor RemoveAccessorCache
        {
            get
            {
                if (_removeaccessorcache == null) { _removeaccessorcache = Event.RemoveAccessor; }
                if (_removeaccessorcache == null) { _removeaccessorcache = new EventAccessor(); }
                return _removeaccessorcache;
            }
            set { _removeaccessorcache = value; }
        }

        public virtual string Name
        {
            get { return Event.Name; }
            set
            {
                if (Event.Name != value)
                {
                    Event.Name = value;

                    OnNameChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnNameChanged(EventArgs e)
        {
            if (NameChanged != null)
            {
                NameChanged(this, e);
            }
        }
        public virtual event EventHandler NameChanged;

        public virtual bool HasRaiseAccessor
        {
            get { return Event.RaiseAccessor != null; }
            set
            {
                if ((Event.RaiseAccessor != null) == value)
                {
                    Event.RaiseAccessor = RaiseAccessorCache;

                    OnHasRaiseAccessorChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnHasRaiseAccessorChanged(EventArgs e)
        {
            if (HasRaiseAccessorChanged != null)
            {
                HasRaiseAccessorChanged(this, e);
            }
        }
        public virtual event EventHandler HasRaiseAccessorChanged;
    }
}



