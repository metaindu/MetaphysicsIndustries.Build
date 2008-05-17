
/*****************************************************************************
 *                                                                           *
 *  ParameterAccessExpressionWrapper.cs                                      *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for ParameterAccessExpression objects that exposes       *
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
    public partial class ParameterAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Parameter, ParameterAccessExpressionWrapper.ParamDummyType>
    {
        private Build.ParameterAccessExpression _parameteraccessexpression;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return ParameterAccessExpression; }
        }
        [BrowsableAttribute(false)]
        public Build.ParameterAccessExpression ParameterAccessExpression
        {
            get { return _parameteraccessexpression; }
        }
        public ParameterAccessExpressionWrapper(Build.ParameterAccessExpression __parameteraccessexpression, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__parameteraccessexpression == null) { throw new ArgumentNullException("__parameteraccessexpression"); }
            _parameteraccessexpression = __parameteraccessexpression;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
            Param = _parameteraccessexpression.Param;
        }
        public ParameterAccessExpressionWrapper()
        {
            _parameteraccessexpression = new Build.ParameterAccessExpression();
        }


        public virtual Parameter Param
        {
            get { return ParameterAccessExpression.Param; }
            set
            {
                if (ParameterAccessExpression.Param != value)
                {
                    ParameterAccessExpression.Param = value;

                    OnParamChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnParamChanged(EventArgs e)
        {
            if (ParamChanged != null)
            {
                ParamChanged(this, e);
            }
        }
        public virtual event EventHandler ParamChanged;

        private TreeNode _paramNode;
        public TreeNode ParamNode
        {
            get { return _paramNode; }
        }
        public class ParamDummyType { }
        Parameter IPropertyRep<Parameter, ParameterAccessExpressionWrapper.ParamDummyType>.Property
        {
            get { return Param; }
            set { Param = value; }
        }
        private PropertyRepWrapper<Parameter, ParameterAccessExpressionWrapper.ParamDummyType> _paramRepWrapper;
        public string GetParamNodeText()
        {
            if (Param == null)
            {
                return "Param";
            }
            else
            {
                return "Param: " + Param.Name;
            }
        }

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _paramNode = GetNewTreeNode(GetParamNodeText());
            _paramRepWrapper = new PropertyRepWrapper<Parameter, ParameterAccessExpressionWrapper.ParamDummyType>(this);
            _paramNode.Tag = _paramRepWrapper;
            parentNode.Nodes.Add(_paramNode);

        }
    }
}



