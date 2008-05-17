# ..\..\Perl files\NodeRanks.txt
 
BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

$datafile = "..\\..\\Perl files\\NodeRanks.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\NodeComparer.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = sort split /[\r\n]+/,$a;

#NodeComparer

$out = '';

$out .= "//\n";
$out .= "//NodeComparer.cs\n";
$out .= "//\n";
$out .= "\n";
$out .= "using System;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Text;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= #clean 
		"    class NodeComparer : IComparer<TreeNode>\n";
$out .= "    {\n";
$out .= "        static NodeComparer()\n";
$out .= "        {\n";
$out .= #clean 
		"            nodetyperank = new Dictionary<NodeType,int>();\n";
$out .= "\n";


@types = ();
%ranks = ();
for $b (@a)
{
  next if $b =~ /^\#/;
  $b =~ /(.*)`(.*)/;
  $type = $1 || '';
  $rank = $2 || '';
  if (length ($type.$rank))
  {
    $ranks{$type} = $rank;
  }
}

sub sorter($$) { $ranks{$_[0]} <=> $ranks{$_[1]} }

@types = reverse sort sorter keys %ranks;

for $type (@types)
{
  $rank = $ranks{$type};
  $out .= "\t\t\tnodetyperank[NodeType.$type] = $rank;\n";
}


$out .= "\n";
$out .= "        }\n";
$out .= "\n";
$out .= #clean 
		"        private static Dictionary<NodeType, int> nodetyperank;\n";
$out .= "\n";
$out .= #clean 
		"        public static Dictionary<NodeType, int> NodeTypeRank\n";
$out .= "        {\n";
$out .= "            get { return nodetyperank; }\n";
$out .= "        }\n";
$out .= "\n";
$out .= #clean 
		"        #region IComparer<TreeNode> Members\n";
$out .= "\n";
$out .= "        public int Compare(TreeNode x, TreeNode y)\n";
$out .= "        {\n";
$out .= "            NodeType tx;\n";
$out .= "            NodeType ty;\n";
$out .= "            tx = editor.CalcNodeType(x);\n";
$out .= "            ty = editor.CalcNodeType(y);\n";
$out .= #clean 
		"            if (NodeTypeRank[tx] > NodeTypeRank[ty]) return -1;\n";
$out .= #clean 
		"            if (NodeTypeRank[tx] < NodeTypeRank[ty]) return 1;\n";
$out .= "            return String.Compare(x.Text.ToLower(), y.Text.ToLower());\n";
$out .= "        }\n";
$out .= "\n";
$out .= "        #endregion\n";
$out .= "\n";
$out .= "        public NodeComparer(ZirconiaTreeControl _editor)\n";
$out .= "        {\n";
$out .= "            editor = _editor;\n";
$out .= "        }\n";
$out .= "\n";
$out .= "        private ZirconiaTreeControl editor;\n";
$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;


