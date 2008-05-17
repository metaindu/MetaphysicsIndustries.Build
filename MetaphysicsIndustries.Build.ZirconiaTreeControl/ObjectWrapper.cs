using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Collections;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public abstract class ObjectWrapper : IProjectElement
    {
        public abstract ProjectElement ProjectElement
        {
            get;
        }

        public virtual string GetNodeText()
        {
            return ProjectElement.GetType().Name;
        }

        private TreeNode _node;
        [BrowsableAttribute(false)]
        public TreeNode Node
        {
            get { return _node; }
            set
            {
                if (_node != value)
                {
                    _node = value;
                    if (value != null)
                    {
                        value.Tag = this;
                    }
                }
            }
        }
        protected virtual void OnNodeChanged(EventArgs e)
        {
            if (NodeChanged != null)
            {
                NodeChanged(this, e);
            }
        }
        public virtual event EventHandler NodeChanged;

        private Set<TreeNode> _extraNodes = new Set<TreeNode>();
        [Browsable(false)]
	    public Set<TreeNode> ExtraNodes
	    {
	      get { return _extraNodes;}
	    }

        protected TreeNode GetNewTreeNode(string text)
        {
            TreeNode node = new TreeNode(text);
            //node.Tag = this;
            ExtraNodes.Add(node);
            return node;
        }

        public virtual void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)
        {
        }

        public virtual void SyncExtraNodes(ZirconiaTreeControl editor)
        {
            foreach (TreeNode node in ExtraNodes)
            {
                editor.SyncTreeToProject(node);
            }
        }

        #region IElementOfProject Members

        [Browsable(false)]
        public Project ParentProject
        {
            get
            {
                return (ProjectElement as IProjectElement).ParentProject; 
            }
        }

        #endregion
    }
}
