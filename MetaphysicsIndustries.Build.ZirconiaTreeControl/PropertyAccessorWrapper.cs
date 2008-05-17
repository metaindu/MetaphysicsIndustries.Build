
/*****************************************************************************
 *                                                                           *
 *  PropertyAccessorWrapper.cs                                               *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for PropertyAccessor objects that exposes useful         *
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
    public partial class PropertyAccessorWrapper : ObjectWrapper
    {
        private Build.PropertyAccessor _propertyaccessor;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return PropertyAccessor; }
        }
        [BrowsableAttribute(false)]
        public Build.PropertyAccessor PropertyAccessor
        {
            get { return _propertyaccessor; }
        }
        public PropertyAccessorWrapper(Build.PropertyAccessor __propertyaccessor, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__propertyaccessor == null) { throw new ArgumentNullException("__propertyaccessor"); }
            _propertyaccessor = __propertyaccessor;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public PropertyAccessorWrapper()
        {
            _propertyaccessor = new Build.PropertyAccessor();
        }


        public virtual bool IsStatic
        {
            get { return PropertyAccessor.IsStatic; }
            set
            {
                if (PropertyAccessor.IsStatic != value)
                {
                    PropertyAccessor.IsStatic = value;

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
            get { return PropertyAccessor.IsSealed; }
            set
            {
                if (PropertyAccessor.IsSealed != value)
                {
                    PropertyAccessor.IsSealed = value;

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
            get { return PropertyAccessor.IsVirtual; }
            set
            {
                if (PropertyAccessor.IsVirtual != value)
                {
                    PropertyAccessor.IsVirtual = value;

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
            get { return PropertyAccessor.Accessibility; }
            set
            {
                if (PropertyAccessor.Accessibility != value)
                {
                    PropertyAccessor.Accessibility = value;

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
        public virtual PropertyAccessorType AccessorType
        {
            get { return PropertyAccessor.AccessorType; }
        }

        [ReadOnlyAttribute(true)]
        private Build.Type _returntype;
        public virtual Build.Type ReturnType
        {
            get
            {
                if (_returntype == null)
                {
                    if (PropertyAccessor.ReturnType is Build.Type)
                    {
                        _returntype = (PropertyAccessor.ReturnType as Build.Type);
                    }
                    else
                    {
                        _returntype = new TypeOfType(PropertyAccessor.ReturnType);
                    }
                }
                
                return _returntype;
            }
        }

        [ReadOnlyAttribute(true)]
        public virtual string Name
        {
            get { return PropertyAccessor.Name; }
        }

        public virtual bool IsOverridden
        {
            get { return PropertyAccessor.IsOverridden; }
            set
            {
                if (PropertyAccessor.IsOverridden != value)
                {
                    PropertyAccessor.IsOverridden = value;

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
            get { return PropertyAccessor.IsAbstract; }
            set
            {
                if (PropertyAccessor.IsAbstract != value)
                {
                    PropertyAccessor.IsAbstract = value;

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



