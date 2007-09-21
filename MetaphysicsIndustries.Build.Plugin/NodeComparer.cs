//
//NodeComparer.cs
//

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.Plugin
{
    class NodeComparer : IComparer<TreeNode>
    {
        static NodeComparer()
        {
            nodetyperank = new Dictionary<NodeType,int>();

			nodetyperank[NodeType.SourceFile] = 210;
			nodetyperank[NodeType.HeaderFile] = 200;
			nodetyperank[NodeType.CodeFile] = 190;
			nodetyperank[NodeType.HeaderInclude] = 180;
			nodetyperank[NodeType.Namespace] = 170;
			nodetyperank[NodeType.Interface] = 160;
			nodetyperank[NodeType.Class] = 150;
			nodetyperank[NodeType.StaticConstructor] = 140;
			nodetyperank[NodeType.Constructor] = 130;
			nodetyperank[NodeType.Destructor] = 120;
			nodetyperank[NodeType.Method] = 110;
			nodetyperank[NodeType.PropertyAccessor] = 106;
			nodetyperank[NodeType.EventAccessor] = 103;
			nodetyperank[NodeType.Property] = 100;
			nodetyperank[NodeType.Event] = 90;
			nodetyperank[NodeType.Field] = 80;
			nodetyperank[NodeType.Parameter] = 77;
			nodetyperank[NodeType.LocalVar] = 75;
			nodetyperank[NodeType.BaseClassInheritance] = 70;
			nodetyperank[NodeType.InterfaceInheritance] = 60;
			nodetyperank[NodeType.Automator] = 50;
			nodetyperank[NodeType.Interlinking] = 40;
			nodetyperank[NodeType.Interrelation] = 30;
			nodetyperank[NodeType.CodeRegion] = 20;
			nodetyperank[NodeType.Statement] = 10;
			nodetyperank[NodeType.Unknown] = -1;

        }

        private static Dictionary<NodeType, int> nodetyperank;

        public static Dictionary<NodeType, int> NodeTypeRank
        {
            get { return nodetyperank; }
        }

        #region IComparer<TreeNode> Members

        public int Compare(TreeNode x, TreeNode y)
        {
            NodeType tx;
            NodeType ty;
            tx = editor.CalcNodeType(x);
            ty = editor.CalcNodeType(y);
            if (NodeTypeRank[tx] > NodeTypeRank[ty]) return -1;
            if (NodeTypeRank[tx] < NodeTypeRank[ty]) return 1;
            return String.Compare(x.Text.ToLower(), y.Text.ToLower());
        }

        #endregion

        public NodeComparer(MyEditor _editor)
        {
            editor = _editor;
        }

        private MyEditor editor;
    }
}



