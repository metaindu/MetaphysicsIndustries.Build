
/*****************************************************************************
 *                                                                           *
 *  ReturnStatementWrapper.cs                                                *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ReturnStatement objects that exposes useful          *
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
    public partial class ReturnStatementWrapper : ObjectWrapper,
        IPropertyRep<Expression, ReturnStatementWrapper.ValueDummyType>
    {
        private Build.ReturnStatement _returnstatement;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ReturnStatement; }
        }
        [BrowsableAttribute(false)]
        public Build.ReturnStatement ReturnStatement
        {
            get { return _returnstatement; }
        }
        public ReturnStatementWrapper(Build.ReturnStatement __returnstatement, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__returnstatement == null) { throw new ArgumentNullException("__returnstatement"); }
            _returnstatement = __returnstatement;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public ReturnStatementWrapper()
        {
            _returnstatement = new Build.ReturnStatement();
        }


        public virtual Expression Value
        {
            get { return ReturnStatement.Value; }
            set
            {
                if (ReturnStatement.Value != value)
                {
                    ReturnStatement.Value = value;

                    OnValueChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnValueChanged(EventArgs e)
        {
            if (ValueChanged != null)
            {
                ValueChanged(this, e);
            }
        }
        public virtual event EventHandler ValueChanged;

        private TreeNode _valueNode;
        public TreeNode ValueNode
        {
            get { return _valueNode; }
        }
        public class ValueDummyType { }
        Expression IPropertyRep<Expression, ReturnStatementWrapper.ValueDummyType>.Property
        {
            get { return Value; }
            set { Value = value; }
        }
        private PropertyRepWrapper<Expression, ReturnStatementWrapper.ValueDummyType> _valueRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _valueNode = GetNewTreeNode("Value");
            _valueRepWrapper = new PropertyRepWrapper<Expression, ReturnStatementWrapper.ValueDummyType>(this);
            _valueNode.Tag = _valueRepWrapper;
            parentNode.Nodes.Add(_valueNode);

        }
    }
}



