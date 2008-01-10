
/*****************************************************************************
 *                                                                           *
 *  DoWhileStatementWrapper.cs                                               *
 *  17 February 2007                                                         *
 *  Date Generated: 10 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for DoWhileStatement objects that exposes useful         *
 *    properties to the component model and the Property Browser window.     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DoWhileStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, DoWhileStatementWrapper.ConditionDummyType>,
        IPropertyRep<Statement, DoWhileStatementWrapper.BlockDummyType>
    {
        private Build.DoWhileStatement _dowhilestatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return DoWhileStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.DoWhileStatement DoWhileStatement
        {
            get { return _dowhilestatement; }
        }
        public DoWhileStatementWrapper(Build.DoWhileStatement __dowhilestatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__dowhilestatement == null) { throw new ArgumentNullException("__dowhilestatement"); }
            _dowhilestatement = __dowhilestatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public DoWhileStatementWrapper()
        {
            _dowhilestatement = new Build.DoWhileStatement();
        }


        public virtual Statement Block
        {
            get { return DoWhileStatement.Block; }
            set
            {
                if (DoWhileStatement.Block != value)
                {
                    DoWhileStatement.Block = value;

                    OnBlockChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnBlockChanged(EventArgs e)
        {
            if (BlockChanged != null)
            {
                BlockChanged(this, e);
            }
        }
        public virtual event EventHandler BlockChanged;

        public virtual Expression Condition
        {
            get { return DoWhileStatement.Condition; }
            set
            {
                if (DoWhileStatement.Condition != value)
                {
                    DoWhileStatement.Condition = value;

                    OnConditionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnConditionChanged(EventArgs e)
        {
            if (ConditionChanged != null)
            {
                ConditionChanged(this, e);
            }
        }
        public virtual event EventHandler ConditionChanged;

        private TreeNode _conditionNode;
        public TreeNode ConditionNode
        {
            get { return _conditionNode; }
        }
        public class ConditionDummyType { }
        Expression IPropertyRep<Expression, DoWhileStatementWrapper.ConditionDummyType>.Property
        {
            get { return Condition; }
            set { Condition = value; }
        }
        private PropertyRepWrapper<Expression, DoWhileStatementWrapper.ConditionDummyType> _conditionRepWrapper;

        private TreeNode _blockNode;
        public TreeNode BlockNode
        {
            get { return _blockNode; }
        }
        public class BlockDummyType { }
        Statement IPropertyRep<Statement, DoWhileStatementWrapper.BlockDummyType>.Property
        {
            get { return Block; }
            set { Block = value; }
        }
        private PropertyRepWrapper<Statement, DoWhileStatementWrapper.BlockDummyType> _blockRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _conditionNode = GetNewTreeNode("Condition");
            _conditionRepWrapper = new PropertyRepWrapper<Expression, DoWhileStatementWrapper.ConditionDummyType>(this);
            _conditionNode.Tag = _conditionRepWrapper;
            parentNode.Nodes.Add(_conditionNode);

            _blockNode = GetNewTreeNode("Block");
            _blockRepWrapper = new PropertyRepWrapper<Statement, DoWhileStatementWrapper.BlockDummyType>(this);
            _blockNode.Tag = _blockRepWrapper;
            parentNode.Nodes.Add(_blockNode);

        }
    }
}



