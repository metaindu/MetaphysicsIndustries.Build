
/*****************************************************************************
 *                                                                           *
 *  IfStatementWrapper.cs                                                    *
 *  17 February 2007                                                         *
 *  Date Generated: 10 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for IfStatement objects that exposes useful properties   *
 *    to the component model and the Property Browser window.                *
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
    public partial class IfStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, IfStatementWrapper.ConditionDummyType>,
        IPropertyRep<Statement, IfStatementWrapper.BlockDummyType>,
        IPropertyRep<Statement, IfStatementWrapper.ElseBlockDummyType>
    {
        private Build.IfStatement _ifstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return IfStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.IfStatement IfStatement
        {
            get { return _ifstatement; }
        }
        public IfStatementWrapper(Build.IfStatement __ifstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__ifstatement == null) { throw new ArgumentNullException("__ifstatement"); }
            _ifstatement = __ifstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public IfStatementWrapper()
        {
            _ifstatement = new Build.IfStatement();
        }


        public virtual Statement ElseBlock
        {
            get { return IfStatement.ElseBlock; }
            set
            {
                if (IfStatement.ElseBlock != value)
                {
                    IfStatement.ElseBlock = value;

                    OnElseBlockChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnElseBlockChanged(EventArgs e)
        {
            if (ElseBlockChanged != null)
            {
                ElseBlockChanged(this, e);
            }
        }
        public virtual event EventHandler ElseBlockChanged;

        public virtual Statement Block
        {
            get { return IfStatement.Block; }
            set
            {
                if (IfStatement.Block != value)
                {
                    IfStatement.Block = value;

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
            get { return IfStatement.Condition; }
            set
            {
                if (IfStatement.Condition != value)
                {
                    IfStatement.Condition = value;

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
        Expression IPropertyRep<Expression, IfStatementWrapper.ConditionDummyType>.Property
        {
            get { return Condition; }
            set { Condition = value; }
        }
        private PropertyRepWrapper<Expression, IfStatementWrapper.ConditionDummyType> _conditionRepWrapper;

        private TreeNode _blockNode;
        public TreeNode BlockNode
        {
            get { return _blockNode; }
        }
        public class BlockDummyType { }
        Statement IPropertyRep<Statement, IfStatementWrapper.BlockDummyType>.Property
        {
            get { return Block; }
            set { Block = value; }
        }
        private PropertyRepWrapper<Statement, IfStatementWrapper.BlockDummyType> _blockRepWrapper;

        private TreeNode _elseBlockNode;
        public TreeNode ElseBlockNode
        {
            get { return _elseBlockNode; }
        }
        public class ElseBlockDummyType { }
        Statement IPropertyRep<Statement, IfStatementWrapper.ElseBlockDummyType>.Property
        {
            get { return ElseBlock; }
            set { ElseBlock = value; }
        }
        private PropertyRepWrapper<Statement, IfStatementWrapper.ElseBlockDummyType> _elseBlockRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _conditionNode = GetNewTreeNode("Condition");
            _conditionRepWrapper = new PropertyRepWrapper<Expression, IfStatementWrapper.ConditionDummyType>(this);
            _conditionNode.Tag = _conditionRepWrapper;
            parentNode.Nodes.Add(_conditionNode);

            _blockNode = GetNewTreeNode("Block");
            _blockRepWrapper = new PropertyRepWrapper<Statement, IfStatementWrapper.BlockDummyType>(this);
            _blockNode.Tag = _blockRepWrapper;
            parentNode.Nodes.Add(_blockNode);

            _elseBlockNode = GetNewTreeNode("ElseBlock");
            _elseBlockRepWrapper = new PropertyRepWrapper<Statement, IfStatementWrapper.ElseBlockDummyType>(this);
            _elseBlockNode.Tag = _elseBlockRepWrapper;
            parentNode.Nodes.Add(_elseBlockNode);

        }
    }
}



