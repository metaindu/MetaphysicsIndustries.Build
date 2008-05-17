
/*****************************************************************************
 *                                                                           *
 *  InterlinkingWrapper.cs                                                   *
 *  17 February 2007                                                         *
 *  Date Generated: 26 January 2008                                          *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for Interlinking objects that exposes useful             *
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
    public partial class InterlinkingWrapper : ObjectWrapper,
        IPropertyRep<Class, InterlinkingWrapper.ParentClassDummyType>,
        IPropertyRep<Class, InterlinkingWrapper.ChildClassDummyType>
    {
        private Build.Interlinking _interlinking;
        [BrowsableAttribute(false)]
        public override ProjectElement ProjectElement
        {
            get { return Interlinking; }
        }
        [BrowsableAttribute(false)]
        public Build.Interlinking Interlinking
        {
            get { return _interlinking; }
        }
        public InterlinkingWrapper(Build.Interlinking __interlinking, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)
        {
            if (__interlinking == null) { throw new ArgumentNullException("__interlinking"); }
            _interlinking = __interlinking;
            Node = node;
            InitExtraNodes(node, nodeImageIndexes);
        }
        public InterlinkingWrapper()
        {
            _interlinking = new Build.Interlinking();
        }


        public virtual bool Ordered
        {
            get { return Interlinking.Ordered; }
            set
            {
                if (Interlinking.Ordered != value)
                {
                    Interlinking.Ordered = value;

                    OnOrderedChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnOrderedChanged(EventArgs e)
        {
            if (OrderedChanged != null)
            {
                OrderedChanged(this, e);
            }
        }
        public virtual event EventHandler OrderedChanged;

        public virtual Class ChildClass
        {
            get { return Interlinking.ChildClass; }
            set
            {
                if (Interlinking.ChildClass != value)
                {
                    Interlinking.ChildClass = value;

                    OnChildClassChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnChildClassChanged(EventArgs e)
        {
            if (ChildClassChanged != null)
            {
                ChildClassChanged(this, e);
            }
        }
        public virtual event EventHandler ChildClassChanged;

        public virtual Class ParentClass
        {
            get { return Interlinking.ParentClass; }
            set
            {
                if (Interlinking.ParentClass != value)
                {
                    Interlinking.ParentClass = value;

                    OnParentClassChanged(new EventArgs());
                }
            }
        }
        protected virtual void OnParentClassChanged(EventArgs e)
        {
            if (ParentClassChanged != null)
            {
                ParentClassChanged(this, e);
            }
        }
        public virtual event EventHandler ParentClassChanged;

        private TreeNode _parentClassNode;
        public TreeNode ParentClassNode
        {
            get { return _parentClassNode; }
        }
        public class ParentClassDummyType { }
        Class IPropertyRep<Class, InterlinkingWrapper.ParentClassDummyType>.Property
        {
            get { return ParentClass; }
            set { ParentClass = value; }
        }
        private PropertyRepWrapper<Class, InterlinkingWrapper.ParentClassDummyType> _parentClassRepWrapper;

        private TreeNode _childClassNode;
        public TreeNode ChildClassNode
        {
            get { return _childClassNode; }
        }
        public class ChildClassDummyType { }
        Class IPropertyRep<Class, InterlinkingWrapper.ChildClassDummyType>.Property
        {
            get { return ChildClass; }
            set { ChildClass = value; }
        }
        private PropertyRepWrapper<Class, InterlinkingWrapper.ChildClassDummyType> _childClassRepWrapper;

        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
            _parentClassNode = GetNewTreeNode("ParentClass");
            _parentClassRepWrapper = new PropertyRepWrapper<Class, InterlinkingWrapper.ParentClassDummyType>(this);
            _parentClassNode.Tag = _parentClassRepWrapper;
            parentNode.Nodes.Add(_parentClassNode);

            _childClassNode = GetNewTreeNode("ChildClass");
            _childClassRepWrapper = new PropertyRepWrapper<Class, InterlinkingWrapper.ChildClassDummyType>(this);
            _childClassNode.Tag = _childClassRepWrapper;
            parentNode.Nodes.Add(_childClassNode);

        }
    }
}



