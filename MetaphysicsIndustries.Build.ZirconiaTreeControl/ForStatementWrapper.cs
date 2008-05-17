
/*****************************************************************************
 *                                                                           *
 *  ForStatementWrapper.cs                                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 10 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ForStatement objects that exposes useful             *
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
    public partial class ForStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, ForStatementWrapper.InitializationDummyType>,
        IPropertyRep<Expression, ForStatementWrapper.ConditionDummyType>,
        IPropertyRep<Expression, ForStatementWrapper.IterationDummyType>,
        IPropertyRep<Statement, ForStatementWrapper.BlockDummyType>
    {
        private Build.ForStatement _forstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ForStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.ForStatement ForStatement
        {
            get { return _forstatement; }
        }
        public ForStatementWrapper(Build.ForStatement __forstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__forstatement == null) { throw new ArgumentNullException("__forstatement"); }
            _forstatement = __forstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ForStatementWrapper()
        {
            _forstatement = new Build.ForStatement();
        }


        public virtual Statement Block
        {
            get { return ForStatement.Block; }
            set
            {
                if (ForStatement.Block != value)
                {
                    ForStatement.Block = value;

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

        public virtual Expression Iteration
        {
            get { return ForStatement.Iteration; }
            set
            {
                if (ForStatement.Iteration != value)
                {
                    ForStatement.Iteration = value;

                    OnIterationChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnIterationChanged(EventArgs e)
        {
            if (IterationChanged != null)
            {
                IterationChanged(this, e);
            }
        }
        public virtual event EventHandler IterationChanged;

        public virtual Expression Initialization
        {
            get { return ForStatement.Initialization; }
            set
            {
                if (ForStatement.Initialization != value)
                {
                    ForStatement.Initialization = value;

                    OnInitializationChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnInitializationChanged(EventArgs e)
        {
            if (InitializationChanged != null)
            {
                InitializationChanged(this, e);
            }
        }
        public virtual event EventHandler InitializationChanged;

        public virtual Expression Condition
        {
            get { return ForStatement.Condition; }
            set
            {
                if (ForStatement.Condition != value)
                {
                    ForStatement.Condition = value;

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

        private TreeNode _initializationNode;
        public TreeNode InitializationNode
        {
            get { return _initializationNode; }
        }
        public class InitializationDummyType { }
        Expression IPropertyRep<Expression, ForStatementWrapper.InitializationDummyType>.Property
        {
            get { return Initialization; }
            set { Initialization = value; }
        }
        private PropertyRepWrapper<Expression, ForStatementWrapper.InitializationDummyType> _initializationRepWrapper;

        private TreeNode _conditionNode;
        public TreeNode ConditionNode
        {
            get { return _conditionNode; }
        }
        public class ConditionDummyType { }
        Expression IPropertyRep<Expression, ForStatementWrapper.ConditionDummyType>.Property
        {
            get { return Condition; }
            set { Condition = value; }
        }
        private PropertyRepWrapper<Expression, ForStatementWrapper.ConditionDummyType> _conditionRepWrapper;

        private TreeNode _iterationNode;
        public TreeNode IterationNode
        {
            get { return _iterationNode; }
        }
        public class IterationDummyType { }
        Expression IPropertyRep<Expression, ForStatementWrapper.IterationDummyType>.Property
        {
            get { return Iteration; }
            set { Iteration = value; }
        }
        private PropertyRepWrapper<Expression, ForStatementWrapper.IterationDummyType> _iterationRepWrapper;

        private TreeNode _blockNode;
        public TreeNode BlockNode
        {
            get { return _blockNode; }
        }
        public class BlockDummyType { }
        Statement IPropertyRep<Statement, ForStatementWrapper.BlockDummyType>.Property
        {
            get { return Block; }
            set { Block = value; }
        }
        private PropertyRepWrapper<Statement, ForStatementWrapper.BlockDummyType> _blockRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _initializationNode = GetNewTreeNode("Initialization");
            _initializationRepWrapper = new PropertyRepWrapper<Expression, ForStatementWrapper.InitializationDummyType>(this);
            _initializationNode.Tag = _initializationRepWrapper;
            parentNode.Nodes.Add(_initializationNode);

            _conditionNode = GetNewTreeNode("Condition");
            _conditionRepWrapper = new PropertyRepWrapper<Expression, ForStatementWrapper.ConditionDummyType>(this);
            _conditionNode.Tag = _conditionRepWrapper;
            parentNode.Nodes.Add(_conditionNode);

            _iterationNode = GetNewTreeNode("Iteration");
            _iterationRepWrapper = new PropertyRepWrapper<Expression, ForStatementWrapper.IterationDummyType>(this);
            _iterationNode.Tag = _iterationRepWrapper;
            parentNode.Nodes.Add(_iterationNode);

            _blockNode = GetNewTreeNode("Block");
            _blockRepWrapper = new PropertyRepWrapper<Statement, ForStatementWrapper.BlockDummyType>(this);
            _blockNode.Tag = _blockRepWrapper;
            parentNode.Nodes.Add(_blockNode);

        }
    }
}



