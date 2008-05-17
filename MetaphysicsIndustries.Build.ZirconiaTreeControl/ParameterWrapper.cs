
/*****************************************************************************
 *                                                                           *
 *  ParameterWrapper.cs                                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Parameter objects that exposes useful properties     *
 *    to the component model and the Property Browser window.                *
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
    public partial class ParameterWrapper : ObjectWrapper
    {
        private Build.Parameter _parameter;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Parameter; }
        }
        [BrowsableAttribute(false)]
        public Build.Parameter Parameter
        {
            get { return _parameter; }
        }
        public ParameterWrapper(Build.Parameter __parameter, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__parameter == null) { throw new ArgumentNullException("__parameter"); }
            _parameter = __parameter;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ParameterWrapper()
        {
            _parameter = new Build.Parameter();
        }


        private Build.Type _type;
        public virtual Build.Type Type
        {
            get
            {
                if (_type == null)
                {
                    if (Parameter.Type is Build.Type)
                    {
                        _type = (Parameter.Type as Build.Type);
                    }
                    else
                    {
                        _type = new TypeOfType(Parameter.Type);
                    }
                }
                
                return _type;
            }
            set
            {
                if (_type != value || Parameter.Type != value/*.InternalType*/)
                {
                    _type = value;
                    Parameter.Type = value/*.InternalType*/;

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
            get { return Parameter.Name; }
            set
            {
                if (Parameter.Name != value)
                {
                    Parameter.Name = value;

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



