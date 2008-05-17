
/*****************************************************************************
 *                                                                           *
 *  StatementListWrapper.cs                                                  *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for StatementList objects that exposes useful            *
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
    public partial class StatementListWrapper : ObjectWrapper
    {
        private Build.StatementList _statementlist;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return StatementList; }
        }
        [BrowsableAttribute(false)]
        public Build.StatementList StatementList
        {
            get { return _statementlist; }
        }
        public StatementListWrapper(Build.StatementList __statementlist, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__statementlist == null) { throw new ArgumentNullException("__statementlist"); }
            _statementlist = __statementlist;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public StatementListWrapper()
        {
            _statementlist = new Build.StatementList();
        }


        [ReadOnlyAttribute(true)]
        public virtual IStatementContainerStatementOrderedChildrenCollection Statements
        {
            get { return StatementList.Statements; }
        }
    }
}



