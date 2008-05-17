
/*****************************************************************************
 *                                                                           *
 *  MethodWrapper.cs                                                         *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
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

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public partial class MethodWrapper : ObjectWrapper,
        IPropertyRep<ParameterWrapperList, MethodWrapper.ParametersDummyType>,
        IPropertyRep<LocalVarWrapperList, MethodWrapper.LocalVarsDummyType>
    {
        private Build.Method _method;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Method; }
        }
        [BrowsableAttribute(false)]
        public Build.Method Method
        {
            get { return _method; }
        }
        public MethodWrapper(Build.Method __method, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__method == null) { throw new ArgumentNullException("__method"); }
            _method = __method;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public MethodWrapper()
        {
            _method = new Build.Method();
        }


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

        [ReadOnlyAttribute(true)]
        public virtual LocalVarWrapperList LocalVars
        {
            get { return new LocalVarWrapperList(Method.LocalVars); }
        }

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

        [ReadOnlyAttribute(true)]
        public virtual ParameterWrapperList Parameters
        {
            get { return new ParameterWrapperList(Method.Parameters); }
        }

        [ReadOnlyAttribute(true)]
        public virtual IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get { return Method.Statements; }
        }

        private Build.Type _returntype;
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

        private TreeNode _parametersNode;
        public TreeNode ParametersNode
        {
            get { return _parametersNode; }
        }
        public class ParametersDummyType { }
        ParameterWrapperList IPropertyRep<ParameterWrapperList, MethodWrapper.ParametersDummyType>.Property
        {
            get { return Parameters; }
            set {  }
        }
        private PropertyRepWrapper<ParameterWrapperList, MethodWrapper.ParametersDummyType> _parametersRepWrapper;

        private TreeNode _localVarsNode;
        public TreeNode LocalVarsNode
        {
            get { return _localVarsNode; }
        }
        public class LocalVarsDummyType { }
        LocalVarWrapperList IPropertyRep<LocalVarWrapperList, MethodWrapper.LocalVarsDummyType>.Property
        {
            get { return LocalVars; }
            set {  }
        }
        private PropertyRepWrapper<LocalVarWrapperList, MethodWrapper.LocalVarsDummyType> _localVarsRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _parametersNode = GetNewTreeNode("Parameters");
            _parametersRepWrapper = new PropertyRepWrapper<ParameterWrapperList, MethodWrapper.ParametersDummyType>(this);
            _parametersNode.Tag = _parametersRepWrapper;
            parentNode.Nodes.Add(_parametersNode);

            _localVarsNode = GetNewTreeNode("LocalVars");
            _localVarsRepWrapper = new PropertyRepWrapper<LocalVarWrapperList, MethodWrapper.LocalVarsDummyType>(this);
            _localVarsNode.Tag = _localVarsRepWrapper;
            parentNode.Nodes.Add(_localVarsNode);

        }
    }
}



