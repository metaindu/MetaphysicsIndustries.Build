# ..\..\Perl files\AddNodeToNodeInfo.txt

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\AddNodeToNodeInfo.txt";
$datatime = (stat $datafile)[9];

$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\MyEditor.SyncTreeToProject.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

%infos = ();
for $b (@a)
{
  next if $b =~ /^\s*\#/;

  #list indexes:
  #1 - Child class name
  #2 - Parent class name
  #3 - IsUnique
  #4 - Menu text
  #5 - Parent's property

  @b = split/`/,$b;
  $child = $b[0];
  $parent = $b[1];

  $unique = ($child =~ /^\!/) || $b[2];
  
  $menutext = $b[3];
  if ((!(defined $menutext)) || length $menutext < 0)
  {
	$menutext = $child;
  }
  
  $parentproperty = $b[4];
  if ((!(defined $parentproperty)) || length $parentproperty < 0)
  {
    if ($unique)
    {
      $parentproperty = $child;
    }
    else
    {
      $parentproperty = build::build_pluralize(($child eq 'Class')?('Interface'):($child));
    }
  }
  
  $itemdesc = $b[5];
  if ((!(defined $itemdesc)) || length $itemdesc < 0)
  {
    $itemdesc = $child;
  }

  $x = { };
  $x->{'child'} = $child;
  $x->{'parent'} = $parent;
  $x->{'unique'} = $unique;
  $x->{'menutext'} = $menutext;
  $x->{'parentproperty'} = $parentproperty;
  $x->{'itemdesc'} = $itemdesc;
  push @{$infos{$parent}}, $x;
}

$out = '';

$out .= "//\n";
$out .= "// MyEditor.SyncTreeToProject.cs\n";
$out .= "//\n";
$out .= "\n";
$out .= "using System;\n";
$out .= "//using System.Collections;\n";
$out .= "using System.ComponentModel;\n";
$out .= "using System.Drawing;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "using System.Runtime.InteropServices;\n";
$out .= "using Microsoft.VisualStudio.Shell.Interop;\n";
$out .= "//using MetaphysicsIndustries.Collections;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Diagnostics;\n";
$out .= "using System.Resources;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.Plugin\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class MyEditor : UserControl//RichTextBox\n";
$out .= "    {\n";
$out .= "        public void SyncTreeToProject(TreeNode node)\n";
$out .= "        {\n";
$out .= "            if (node != null)\n";
$out .= "            {\n";
$out .= "                node.Nodes.Clear();\n";
$out .= "\n";
#$out .= "                TreeNode    n;\n";
$out .= "                NodeType nt;\n";
$out .= "                nt = CalcNodeType(node);\n";
$out .= "                switch (nt)\n";
$out .= "                {\n";

for $parent (keys %infos)
{
  $out .= "\t\t\t\t\tcase NodeType.$parent\:\n";
  $out .= "\t\t\t\t\t\t{\n";
  $out .= "\t\t\t\t\t\t\tMetaphysicsIndustries.Build.$parent parent;\n";
  $out .= "\t\t\t\t\t\t\tTreeNode node2;\n";
  $out .= "\n";
  $out .= "\t\t\t\t\t\t\tparent = (node.Tag as ${parent}Wrapper).$parent;\n";
  $out .= "\n";

  for $b (@{$infos{$parent}})
  {
    $child = $b->{'child'};
    $unique = $b->{'unique'};
    $menutext = $b->{'menutext'};
    $parentproperty = $b->{'parentproperty'};
    $itemdesc = $b->{'itemdesc'};
    
    if ($unique)
    {
      $out .= "\t\t\t\t\t\t\tif (parent.$parentproperty != null)\n";
      $out .= "\t\t\t\t\t\t\t{\n";
      $out .= "\t\t\t\t\t\t\t\tnode2 = Generate${child}Node(parent.$parentproperty);\n";
      $out .= "\t\t\t\t\t\t\t\tnode.Nodes.Add(node2);\n";
      $out .= "\t\t\t\t\t\t\t\tSyncTreeToProject(node2);\n";
      $out .= "\t\t\t\t\t\t\t}\n";
    }
    else
    {
      if ($child eq 'Class' and $parentproperty eq 'Interfaces')
      {
        $out .= "\t\t\t\t\t\t\tforeach (MetaphysicsIndustries.Build.Interface child in parent.$parentproperty)\n";
      }
      else
      {
        $out .= "\t\t\t\t\t\t\tforeach (MetaphysicsIndustries.Build.$child child in parent.$parentproperty)\n";
      }
      $out .= "\t\t\t\t\t\t\t{\n";
#      $out .= "\t\t\t\t\t\t\t\tn = new TreeNode();\n";
#      $out .= "\t\t\t\t\t\t\t\ttreeView1.SelectedNode = node;\n";
#      $out .= "\t\t\t\t\t\t\t\tthis.Add${itemdesc}To${parent}_Click(null, null);\n";
      if ($child eq 'Class' and $parentproperty eq 'Interfaces')
      {
        $out .= "\t\t\t\t\t\t\t\tif (child.GetType() != typeof(MetaphysicsIndustries.Build.Class)) { continue; }\n";
      }
      elsif ($child eq 'Interface' and $parentproperty eq 'Interfaces')
      {
        $out .= "\t\t\t\t\t\t\t\tif (child.GetType() != typeof(MetaphysicsIndustries.Build.Interface)) { continue; }\n";
      }
      if ($child eq 'Class' and $parentproperty eq 'Interfaces')
      {
        $out .= "\t\t\t\t\t\t\t\tnode2 = Generate${child}Node(child as MetaphysicsIndustries.Build.Class);\n";
      }
      else
      {
        $out .= "\t\t\t\t\t\t\t\tnode2 = Generate${child}Node(child);\n";
      }
      $out .= "\t\t\t\t\t\t\t\tnode.Nodes.Add(node2);\n";
      $out .= "\t\t\t\t\t\t\t\tSyncTreeToProject(node2);\n";
      $out .= "\t\t\t\t\t\t\t}\n";
    }
  }
  $out .= "\n";
  $out .= "\t\t\t\t\t\t\tSortNodes(node);\n";
  $out .= "\t\t\t\t\t\t\tnode.Expand();\n";
  $out .= "\t\t\t\t\t\t}\n";
  $out .= "\t\t\t\t\t\tbreak;\n";
  $out .= "\n";
}

$out .= "\n";
$out .= "                }\n";
$out .= "            }\n";
$out .= "            else\n";
$out .= "            {\n";
$out .= "                this.treeView1.Nodes.Clear();\n";
$out .= "                NodeTags.Clear();\n";
$out .= "\n";
$out .= "                TreeNode    n;\n";
$out .= "                n = new TreeNode();\n";
$out .= "                n.Text = \"[Global Namespace]\";\n";
$out .= "                n.ImageIndex = NodeImageIndex[NodeType.Namespace];\n";
$out .= "                n.SelectedImageIndex = NodeImageIndex[NodeType.Namespace];\n";
$out .= "                n.Tag = new NamespaceWrapper(this.Project.GlobalNamespace);\n";
$out .= "                NodeTags[this.Project.GlobalNamespace] = n;\n";
$out .= "                treeView1.Nodes.Add(n);\n";
$out .= "\n";
$out .= "                this.SyncTreeToProject(n);\n";
$out .= "            }\n";
$out .= "        }\n";
$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;

