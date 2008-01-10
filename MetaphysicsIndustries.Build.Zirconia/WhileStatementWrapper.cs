
/*****************************************************************************
 *                                                                           *
 *  WhileStatementWrapper.cs                                                 *
 *  17 February 2007                                                         *
 *  Date Generated: 10 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for WhileStatement objects that exposes useful           *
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
    public partial class WhileStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, WhileStatementWrapper.ConditionDummyType>,
        IPropertyRep<Statement, WhileStatementWrapper.BlockDummyType>
    {
        private Build.WhileStatement _whilestatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return WhileStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.WhileStatement WhileStatement
        {
            get { return _whilestatement; }
        }
        public WhileStatementWrapper(Build.WhileStatement __whilestatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__whilestatement == null) { throw new ArgumentNullException("__whilestatement"); }
            _whilestatement = __whilestatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public WhileStatementWrapper()
        {
            _whilestatement = new Build.WhileStatement();
        }


        public virtual Statement Block
        {
            get { return WhileStatement.Block; }
            set
            {
                if (WhileStatement.Block != value)
                {
                    WhileStatement.Block = value;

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
            get { return WhileStatement.Condition; }
            set
            {
                if (WhileStatement.Condition != value)
                {
                    WhileStatement.Condition = value;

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
        Expression IPropertyRep<Expression, WhileStatementWrapper.ConditionDummyType>.Property
        {
            get { return Condition; }
            set { Condition = value; }
        }
        private PropertyRepWrapper<Expression, WhileStatementWrapper.ConditionDummyType> _conditionRepWrapper;

        private TreeNode _blockNode;
        public TreeNode BlockNode
        {
            get { return _blockNode; }
        }
        public class BlockDummyType { }
        Statement IPropertyRep<Statement, WhileStatementWrapper.BlockDummyType>.Property
        {
            get { return Block; }
            set { Block = value; }
        }
        private PropertyRepWrapper<Statement, WhileStatementWrapper.BlockDummyType> _blockRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _conditionNode = GetNewTreeNode("Condition");
            _conditionRepWrapper = new PropertyRepWrapper<Expression, WhileStatementWrapper.ConditionDummyType>(this);
            _conditionNode.Tag = _conditionRepWrapper;
            parentNode.Nodes.Add(_conditionNode);

            _blockNode = GetNewTreeNode("Block");
            _blockRepWrapper = new PropertyRepWrapper<Statement, WhileStatementWrapper.BlockDummyType>(this);
            _blockNode.Tag = _blockRepWrapper;
            parentNode.Nodes.Add(_blockNode);

        }
    }
}



