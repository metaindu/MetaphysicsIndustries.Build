
/*****************************************************************************
 *                                                                           *
 *  NopStatementWrapper.cs                                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for NopStatement objects that exposes useful             *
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
    public partial class NopStatementWrapper : ObjectWrapper
    {
        private Build.NopStatement _nopstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return NopStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.NopStatement NopStatement
        {
            get { return _nopstatement; }
        }
        public NopStatementWrapper(Build.NopStatement __nopstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__nopstatement == null) { throw new ArgumentNullException("__nopstatement"); }
            _nopstatement = __nopstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public NopStatementWrapper()
        {
            _nopstatement = new Build.NopStatement();
        }

    }
}



