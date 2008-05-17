
/*****************************************************************************
 *                                                                           *
 *  LocalVarAccessExpressionWrapper.cs                                       *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for LocalVarAccessExpression objects that exposes        *
 *    useful properties to the component model and the Property Browser      *
 *    window.                                                                *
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
    public partial class LocalVarAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<LocalVar, LocalVarAccessExpressionWrapper.VariableDummyType>
    {
        private Build.LocalVarAccessExpression _localvaraccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return LocalVarAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.LocalVarAccessExpression LocalVarAccessExpression
        {
            get { return _localvaraccessexpression; }
        }
        public LocalVarAccessExpressionWrapper(Build.LocalVarAccessExpression __localvaraccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__localvaraccessexpression == null) { throw new ArgumentNullException("__localvaraccessexpression"); }
            _localvaraccessexpression = __localvaraccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Variable = _localvaraccessexpression.Variable;
        }
        public LocalVarAccessExpressionWrapper()
        {
            _localvaraccessexpression = new Build.LocalVarAccessExpression();
        }


        public virtual LocalVar Variable
        {
            get { return LocalVarAccessExpression.Variable; }
            set
            {
                if (LocalVarAccessExpression.Variable != value)
                {
                    LocalVarAccessExpression.Variable = value;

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
        LocalVar IPropertyRep<LocalVar, LocalVarAccessExpressionWrapper.VariableDummyType>.Property
        {
            get { return Variable; }
            set { Variable = value; }
        }
        private PropertyRepWrapper<LocalVar, LocalVarAccessExpressionWrapper.VariableDummyType> _variableRepWrapper;
        public string GetVariableNodeText()
        {
            if (Variable == null)
            {
                return "Variable";
            }
            else
            {
                return "Variable: " + Variable.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _variableNode = GetNewTreeNode(GetVariableNodeText());
            _variableRepWrapper = new PropertyRepWrapper<LocalVar, LocalVarAccessExpressionWrapper.VariableDummyType>(this);
            _variableNode.Tag = _variableRepWrapper;
            parentNode.Nodes.Add(_variableNode);

        }
    }
}



