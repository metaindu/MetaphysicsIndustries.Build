
/*****************************************************************************
 *                                                                           *
 *  LocalVarWrapper.cs                                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LocalVar objects that exposes useful properties to   *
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
    public partial class LocalVarWrapper : ObjectWrapper
    {
        private Build.LocalVar _localvar;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LocalVar; }
        }
        [BrowsableAttribute(false)]
        public Build.LocalVar LocalVar
        {
            get { return _localvar; }
        }
        public LocalVarWrapper(Build.LocalVar __localvar, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__localvar == null) { throw new ArgumentNullException("__localvar"); }
            _localvar = __localvar;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public LocalVarWrapper()
        {
            _localvar = new Build.LocalVar();
        }


        private Build.Type _type;
        public virtual Build.Type Type
        {
            get
            {
                if (_type == null)
                {
                    if (LocalVar.Type is Build.Type)
                    {
                        _type = (LocalVar.Type as Build.Type);
                    }
                    else
                    {
                        _type = new TypeOfType(LocalVar.Type);
                    }
                }
                
                return _type;
            }
            set
            {
                if (_type != value || LocalVar.Type != value/*.InternalType*/)
                {
                    _type = value;
                    LocalVar.Type = value/*.InternalType*/;

                    OnTypeChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnTypeChanged(EventArgs e)
        {
            if (TypeChanged != null)
            {
                TypeChanged(this, e);
            }
        }
        public virtual event EventHandler TypeChanged;

        public virtual string Name
        {
            get { return LocalVar.Name; }
            set
            {
                if (LocalVar.Name != value)
                {
                    LocalVar.Name = value;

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
    }
}



