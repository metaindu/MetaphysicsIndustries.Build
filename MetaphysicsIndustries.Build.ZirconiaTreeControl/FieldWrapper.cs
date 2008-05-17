
/*****************************************************************************
 *                                                                           *
 *  FieldWrapper.cs                                                          *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Field objects that exposes useful properties to      *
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
    public partial class FieldWrapper : ObjectWrapper
    {
        private Build.Field _field;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Field; }
        }
        [BrowsableAttribute(false)]
        public Build.Field Field
        {
            get { return _field; }
        }
        public FieldWrapper(Build.Field __field, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__field == null) { throw new ArgumentNullException("__field"); }
            _field = __field;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public FieldWrapper()
        {
            _field = new Build.Field();
        }


        public virtual bool IsStatic
        {
            get { return Field.IsStatic; }
            set
            {
                if (Field.IsStatic != value)
                {
                    Field.IsStatic = value;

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

        public virtual MemberAccessibility Accessibility
        {
            get { return Field.Accessibility; }
            set
            {
                if (Field.Accessibility != value)
                {
                    Field.Accessibility = value;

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

        public virtual bool IsLiteral
        {
            get { return Field.IsLiteral; }
            set
            {
                if (Field.IsLiteral != value)
                {
                    Field.IsLiteral = value;

                    OnIsLiteralChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsLiteralChanged(EventArgs e)
        {
            if (IsLiteralChanged != null)
            {
                IsLiteralChanged(this, e);
            }
        }
        public virtual event EventHandler IsLiteralChanged;

        private Build.Type _fieldtype;
        public virtual Build.Type FieldType
        {
            get
            {
                if (_fieldtype == null)
                {
                    if (Field.FieldType is Build.Type)
                    {
                        _fieldtype = (Field.FieldType as Build.Type);
                    }
                    else
                    {
                        _fieldtype = new TypeOfType(Field.FieldType);
                    }
                }
                
                return _fieldtype;
            }
            set
            {
                if (_fieldtype != value || Field.FieldType != value/*.InternalType*/)
                {
                    _fieldtype = value;
                    Field.FieldType = value/*.InternalType*/;

                    OnFieldTypeChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnFieldTypeChanged(EventArgs e)
        {
            if (FieldTypeChanged != null)
            {
                FieldTypeChanged(this, e);
            }
        }
        public virtual event EventHandler FieldTypeChanged;

        public virtual string Name
        {
            get { return Field.Name; }
            set
            {
                if (Field.Name != value)
                {
                    Field.Name = value;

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

        public virtual bool IsInitOnly
        {
            get { return Field.IsInitOnly; }
            set
            {
                if (Field.IsInitOnly != value)
                {
                    Field.IsInitOnly = value;

                    OnIsInitOnlyChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIsInitOnlyChanged(EventArgs e)
        {
            if (IsInitOnlyChanged != null)
            {
                IsInitOnlyChanged(this, e);
            }
        }
        public virtual event EventHandler IsInitOnlyChanged;
    }
}



