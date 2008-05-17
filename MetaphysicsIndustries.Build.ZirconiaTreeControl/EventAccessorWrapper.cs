
/*****************************************************************************
 *                                                                           *
 *  EventAccessorWrapper.cs                                                  *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for EventAccessor objects that exposes useful            *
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
    public partial class EventAccessorWrapper : ObjectWrapper
    {
        private Build.EventAccessor _eventaccessor;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return EventAccessor; }
        }
        [BrowsableAttribute(false)]
        public Build.EventAccessor EventAccessor
        {
            get { return _eventaccessor; }
        }
        public EventAccessorWrapper(Build.EventAccessor __eventaccessor, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__eventaccessor == null) { throw new ArgumentNullException("__eventaccessor"); }
            _eventaccessor = __eventaccessor;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public EventAccessorWrapper()
        {
            _eventaccessor = new Build.EventAccessor();
        }


        public virtual bool IsStatic
        {
            get { return EventAccessor.IsStatic; }
            set
            {
                if (EventAccessor.IsStatic != value)
                {
                    EventAccessor.IsStatic = value;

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

        public virtual bool IsSealed
        {
            get { return EventAccessor.IsSealed; }
            set
            {
                if (EventAccessor.IsSealed != value)
                {
                    EventAccessor.IsSealed = value;

                    OnIsSealedChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsSealedChanged(EventArgs e)
        {
            if (IsSealedChanged != null)
            {
                IsSealedChanged(this, e);
            }
        }
        public virtual event EventHandler IsSealedChanged;

        public virtual bool IsVirtual
        {
            get { return EventAccessor.IsVirtual; }
            set
            {
                if (EventAccessor.IsVirtual != value)
                {
                    EventAccessor.IsVirtual = value;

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

        public virtual MemberAccessibility Accessibility
        {
            get { return EventAccessor.Accessibility; }
            set
            {
                if (EventAccessor.Accessibility != value)
                {
                    EventAccessor.Accessibility = value;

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

        [ReadOnlyAttribute(true)]
        public virtual EventAccessorType AccessorType
        {
            get { return EventAccessor.AccessorType; }
        }

        [ReadOnlyAttribute(true)]
        private Build.Type _returntype;
        public virtual Build.Type ReturnType
        {
            get
            {
                if (_returntype == null)
                {
                    if (EventAccessor.ReturnType is Build.Type)
                    {
                        _returntype = (EventAccessor.ReturnType as Build.Type);
                    }
                    else
                    {
                        _returntype = new TypeOfType(EventAccessor.ReturnType);
                    }
                }
                
                return _returntype;
            }
        }

        [ReadOnlyAttribute(true)]
        public virtual string Name
        {
            get { return EventAccessor.Name; }
        }

        public virtual bool IsOverridden
        {
            get { return EventAccessor.IsOverridden; }
            set
            {
                if (EventAccessor.IsOverridden != value)
                {
                    EventAccessor.IsOverridden = value;

                    OnIsOverriddenChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsOverriddenChanged(EventArgs e)
        {
            if (IsOverriddenChanged != null)
            {
                IsOverriddenChanged(this, e);
            }
        }
        public virtual event EventHandler IsOverriddenChanged;

        public virtual bool IsAbstract
        {
            get { return EventAccessor.IsAbstract; }
            set
            {
                if (EventAccessor.IsAbstract != value)
                {
                    EventAccessor.IsAbstract = value;

                    OnIsAbstractChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsAbstractChanged(EventArgs e)
        {
            if (IsAbstractChanged != null)
            {
                IsAbstractChanged(this, e);
            }
        }
        public virtual event EventHandler IsAbstractChanged;
    }
}



