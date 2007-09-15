/*****************************************************************************
 *                                                                           *
 *  StatementWrapper.cs                                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 24 March 2007                                            *
 *  Project: MetaphysicsIndustries.Build.Plugin                              *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Statement objects that exposes useful properties     *
 *    to the component model and the Property Browser window.                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build.Plugin
{
    public class StatementWrapper
    {
        protected Build.Statement _statement;
        [BrowsableAttribute(false)]
        public Build.Statement Statement
        {
            get { return _statement; }
        }
        public StatementWrapper(Build.Statement __statement)
        {
            if (__statement == null) { throw new ArgumentNullException("__statement"); }
            _statement = __statement;
        }
        public StatementWrapper()
        {
            //_statement = new Build.Statement();
        }

        protected System.Windows.Forms.TreeNode _node;
        [BrowsableAttribute(false)]
        public System.Windows.Forms.TreeNode Node
        {
            get { return _node; }
            set
            {
                if (_node != value)
                {
                    _node = value;
                    ((System.Windows.Forms.TreeNode)value).Tag = this;
                }
            }
        }
        protected virtual void OnNodeChanged(EventArgs e)
        {
            if (NodeChanged != null)
            {
                NodeChanged(this, e);
            }
        }
        public virtual event EventHandler NodeChanged;
    }
}



