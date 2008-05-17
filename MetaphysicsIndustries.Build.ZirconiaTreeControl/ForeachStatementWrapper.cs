
/*****************************************************************************
 *                                                                           *
 *  ForeachStatementWrapper.cs                                               *
 *  17 February 2007                                                         *
 *  Date Generated: 10 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ForeachStatement objects that exposes useful         *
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
    public partial class ForeachStatementWrapper : ObjectWrapper,
        IPropertyRep<LocalVar, ForeachStatementWrapper.VariableDummyType>,
        IPropertyRep<Expression, ForeachStatementWrapper.CollectionDummyType>,
        IPropertyRep<Statement, ForeachStatementWrapper.BlockDummyType>
    {
        private Build.ForeachStatement _foreachstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ForeachStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.ForeachStatement ForeachStatement
        {
            get { return _foreachstatement; }
        }
        public ForeachStatementWrapper(Build.ForeachStatement __foreachstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__foreachstatement == null) { throw new ArgumentNullException("__foreachstatement"); }
            _foreachstatement = __foreachstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ForeachStatementWrapper()
        {
            _foreachstatement = new Build.ForeachStatement();
        }


        public virtual Statement Block
        {
            get { return ForeachStatement.Block; }
            set
            {
                if (ForeachStatement.Block != value)
                {
                    ForeachStatement.Block = value;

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

        public virtual Expression Collection
        {
            get { return ForeachStatement.Collection; }
            set
            {
                if (ForeachStatement.Collection != value)
                {
                    ForeachStatement.Collection = value;

                    OnCollectionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnCollectionChanged(EventArgs e)
        {
            if (CollectionChanged != null)
            {
                CollectionChanged(this, e);
            }
        }
        public virtual event EventHandler CollectionChanged;

        public virtual LocalVar Variable
        {
            get { return ForeachStatement.Variable; }
            set
            {
                if (ForeachStatement.Variable != value)
                {
                    ForeachStatement.Variable = value;

                    OnVariableChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnVariableChanged(EventArgs e)
        {
            if (VariableChanged != null)
            {
                VariableChanged(this, e);
            }
        }
        public virtual event EventHandler VariableChanged;

        private TreeNode _variableNode;
        public TreeNode VariableNode
        {
            get { return _variableNode; }
        }
        public class VariableDummyType { }
        LocalVar IPropertyRep<LocalVar, ForeachStatementWrapper.VariableDummyType>.Property
        {
            get { return Variable; }
            set { Variable = value; }
        }
        private PropertyRepWrapper<LocalVar, ForeachStatementWrapper.VariableDummyType> _variableRepWrapper;

        private TreeNode _collectionNode;
        public TreeNode CollectionNode
        {
            get { return _collectionNode; }
        }
        public class CollectionDummyType { }
        Expression IPropertyRep<Expression, ForeachStatementWrapper.CollectionDummyType>.Property
        {
            get { return Collection; }
            set { Collection = value; }
        }
        private PropertyRepWrapper<Expression, ForeachStatementWrapper.CollectionDummyType> _collectionRepWrapper;

        private TreeNode _blockNode;
        public TreeNode BlockNode
        {
            get { return _blockNode; }
        }
        public class BlockDummyType { }
        Statement IPropertyRep<Statement, ForeachStatementWrapper.BlockDummyType>.Property
        {
            get { return Block; }
            set { Block = value; }
        }
        private PropertyRepWrapper<Statement, ForeachStatementWrapper.BlockDummyType> _blockRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _variableNode = GetNewTreeNode("Variable");
            _variableRepWrapper = new PropertyRepWrapper<LocalVar, ForeachStatementWrapper.VariableDummyType>(this);
            _variableNode.Tag = _variableRepWrapper;
            parentNode.Nodes.Add(_variableNode);

            _collectionNode = GetNewTreeNode("Collection");
            _collectionRepWrapper = new PropertyRepWrapper<Expression, ForeachStatementWrapper.CollectionDummyType>(this);
            _collectionNode.Tag = _collectionRepWrapper;
            parentNode.Nodes.Add(_collectionNode);

            _blockNode = GetNewTreeNode("Block");
            _blockRepWrapper = new PropertyRepWrapper<Statement, ForeachStatementWrapper.BlockDummyType>(this);
            _blockNode.Tag = _blockRepWrapper;
            parentNode.Nodes.Add(_blockNode);

        }
    }
}



