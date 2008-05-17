
/*****************************************************************************
 *                                                                           *
 *  PropertyWrapper.cs                                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Property objects that exposes useful properties to   *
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
    public partial class PropertyWrapper : ObjectWrapper
    {
        private Build.Property _property;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Property; }
        }
        [BrowsableAttribute(false)]
        public Build.Property Property
        {
            get { return _property; }
        }
        public PropertyWrapper(Build.Property __property, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__property == null) { throw new ArgumentNullException("__property"); }
            _property = __property;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public PropertyWrapper()
        {
            _property = new Build.Property();
        }


        public virtual bool IsStatic
        {
            get { return Property.IsStatic; }
            set
            {
                if (Property.IsStatic != value)
                {
                    Property.IsStatic = value;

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
            get { return Property.IsVirtual; }
            set
            {
                if (Property.IsVirtual != value)
                {
                    Property.IsVirtual = value;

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

        private PropertyAccessor _getaccessorcache;
        protected PropertyAccessor GetAccessorCache
        {
            get
            {
                if (_getaccessorcache == null) { _getaccessorcache = Property.GetAccessor; }
                if (_getaccessorcache == null) { _getaccessorcache = new PropertyAccessor(); }
                return _getaccessorcache;
            }
            set { _getaccessorcache = value; }
        }

        public virtual MemberAccessibility Accessibility
        {
            get { return Property.Accessibility; }
            set
            {
                if (Property.Accessibility != value)
                {
                    Property.Accessibility = value;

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

        private Build.Type _propertytype;
        public virtual Build.Type PropertyType
        {
            get
            {
                if (_propertytype == null)
                {
                    if (Property.PropertyType is Build.Type)
                    {
                        _propertytype = (Property.PropertyType as Build.Type);
                    }
                    else
                    {
                        _propertytype = new TypeOfType(Property.PropertyType);
                    }
                }
                
                return _propertytype;
            }
            set
            {
                if (_propertytype != value || Property.PropertyType != value/*.InternalType*/)
                {
                    _propertytype = value;
                    Property.PropertyType = value/*.InternalType*/;

                    OnPropertyTypeChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnPropertyTypeChanged(EventArgs e)
        {
            if (PropertyTypeChanged != null)
            {
                PropertyTypeChanged(this, e);
            }
        }
        public virtual event EventHandler PropertyTypeChanged;

        private PropertyAccessor _setaccessorcache;
        protected PropertyAccessor SetAccessorCache
        {
            get
            {
                if (_setaccessorcache == null) { _setaccessorcache = Property.SetAccessor; }
                if (_setaccessorcache == null) { _setaccessorcache = new PropertyAccessor(); }
                return _setaccessorcache;
            }
            set { _setaccessorcache = value; }
        }

        public virtual bool HasSetAccessor
        {
            get { return Property.SetAccessor != null; }
            set
            {
                if ((Property.SetAccessor != null) == value)
                {
                    Property.SetAccessor = SetAccessorCache;

                    OnHasSetAccessorChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnHasSetAccessorChanged(EventArgs e)
        {
            if (HasSetAccessorChanged != null)
            {
                HasSetAccessorChanged(this, e);
            }
        }
        public virtual event EventHandler HasSetAccessorChanged;

        public virtual string Name
        {
            get { return Property.Name; }
            set
            {
                if (Property.Name != value)
                {
                    Property.Name = value;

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

        public virtual bool HasGetAccessor
        {
            get { return Property.GetAccessor != null; }
            set
            {
                if ((Property.GetAccessor != null) == value)
                {
                    Property.GetAccessor = GetAccessorCache;

                    OnHasGetAccessorChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnHasGetAccessorChanged(EventArgs e)
        {
            if (HasGetAccessorChanged != null)
            {
                HasGetAccessorChanged(this, e);
            }
        }
        public virtual event EventHandler HasGetAccessorChanged;
    }
}



