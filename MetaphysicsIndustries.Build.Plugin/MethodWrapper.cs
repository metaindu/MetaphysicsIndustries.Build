/*****************************************************************************
 *                                                                           *
 *  MethodWrapper.cs                                                         *
 *  17 February 2007                                                         *
 *  Date Generated: 15 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build.Plugin                              *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Method objects that exposes useful properties to     *
 *    the component model and the Property Browser window.                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Plugin
{
    public class MethodWrapper : ObjectWrapper
    {
        protected Build.Method _method;
        [BrowsableAttribute(false)]
        public override object Object
        {
            get { return Method; }
        }
        [BrowsableAttribute(false)]
        public Build.Method Method
        {
            get { return _method; }
        }
        public MethodWrapper(Build.Method __method, TreeNode node)
        {
            if (__method == null) { throw new ArgumentNullException("__method"); }
            _method = __method;
            Node = node;
            InitExtraNodes(node);
        }
        public MethodWrapper()
        {
            _method = new Build.Method();
        }


        public virtual string Name
        {
            get { return Method.Name; }
            set
            {
                if (Method.Name != value)
                {
                    Method.Name = value;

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

        public virtual MemberAccessibility Accessibility
        {
            get { return Method.Accessibility; }
            set
            {
                if (Method.Accessibility != value)
                {
                    Method.Accessibility = value;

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

        protected Build.Type _returntype;
        public virtual Build.Type ReturnType
        {
            get
            {
                if (_returntype == null)
                {
                    if (Method.ReturnType is Build.Type)
                    {
                        _returntype = (Method.ReturnType as Build.Type);
                    }
                    else
                    {
                        _returntype = new TypeOfType(Method.ReturnType);
                    }
                }
                
                return _returntype;
            }
            set
            {
                if (_returntype != value || Method.ReturnType != value/*.InternalType*/)
                {
                    _returntype = value;
                    Method.ReturnType = value/*.InternalType*/;

                    OnReturnTypeChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnReturnTypeChanged(EventArgs e)
        {
            if (ReturnTypeChanged != null)
            {
                ReturnTypeChanged(this, e);
            }
        }
        public virtual event EventHandler ReturnTypeChanged;

        [ReadOnlyAttribute(true)]
        public virtual ParameterWrapperList Parameters
        {
            get { return new ParameterWrapperList(Method.Parameters); }
        }

        public virtual bool IsVirtual
        {
            get { return Method.IsVirtual; }
            set
            {
                if (Method.IsVirtual != value)
                {
                    Method.IsVirtual = value;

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

        public virtual bool IsAbstract
        {
            get { return Method.IsAbstract; }
            set
            {
                if (Method.IsAbstract != value)
                {
                    Method.IsAbstract = value;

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

        public virtual bool IsSealed
        {
            get { return Method.IsSealed; }
            set
            {
                if (Method.IsSealed != value)
                {
                    Method.IsSealed = value;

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

        public virtual bool IsOverridden
        {
            get { return Method.IsOverridden; }
            set
            {
                if (Method.IsOverridden != value)
                {
                    Method.IsOverridden = value;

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

        public virtual bool IsStatic
        {
            get { return Method.IsStatic; }
            set
            {
                if (Method.IsStatic != value)
                {
                    Method.IsStatic = value;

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

        [ReadOnlyAttribute(true)]
        public virtual IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get { return Method.Statements; }
        }
    }
}



