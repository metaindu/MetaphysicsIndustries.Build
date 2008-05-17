
/*****************************************************************************
 *                                                                           *
 *  ExpressionStatementWrapper.cs                                            *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ExpressionStatement objects that exposes useful      *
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
    public partial class ExpressionStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, ExpressionStatementWrapper.ExpressionDummyType>
    {
        private Build.ExpressionStatement _expressionstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ExpressionStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.ExpressionStatement ExpressionStatement
        {
            get { return _expressionstatement; }
        }
        public ExpressionStatementWrapper(Build.ExpressionStatement __expressionstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__expressionstatement == null) { throw new ArgumentNullException("__expressionstatement"); }
            _expressionstatement = __expressionstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ExpressionStatementWrapper()
        {
            _expressionstatement = new Build.ExpressionStatement();
        }


        public virtual Expression Expression
        {
            get { return ExpressionStatement.Expression; }
            set
            {
                if (ExpressionStatement.Expression != value)
                {
                    ExpressionStatement.Expression = value;

                    OnExpressionChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnExpressionChanged(EventArgs e)
        {
            if (ExpressionChanged != null)
            {
                ExpressionChanged(this, e);
            }
        }
        public virtual event EventHandler ExpressionChanged;

        private TreeNode _expressionNode;
        public TreeNode ExpressionNode
        {
            get { return _expressionNode; }
        }
        public class ExpressionDummyType { }
        Expression IPropertyRep<Expression, ExpressionStatementWrapper.ExpressionDummyType>.Property
        {
            get { return Expression; }
            set { Expression = value; }
        }
        private PropertyRepWrapper<Expression, ExpressionStatementWrapper.ExpressionDummyType> _expressionRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _expressionNode = GetNewTreeNode("Expression");
            _expressionRepWrapper = new PropertyRepWrapper<Expression, ExpressionStatementWrapper.ExpressionDummyType>(this);
            _expressionNode.Tag = _expressionRepWrapper;
            parentNode.Nodes.Add(_expressionNode);

        }
    }
}



