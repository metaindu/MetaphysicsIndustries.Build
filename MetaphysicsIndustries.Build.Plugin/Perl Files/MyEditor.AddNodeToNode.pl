# ..\..\Perl files\AddNodeToNodeInfo.txt

#note:	eventually, we'll be able to gather this kind of information from
#		the interlinkings specified in the project.

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\AddNodeToNodeInfo.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\MyEditor.AddNodeToNode.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

$out = '';

$out .= "//\n";
$out .= "// MyEditor.AddNodeToNode.cs\n";
$out .= "//\n\n";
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
$out .= #clean
		 "        Dictionary<object, TreeNode> NodeTags;\n";
$out .= "\n";


%parents = ();
%infos = ();
for $b (@a)
{
  next if $b =~ /^\#/;
  
  #list indexes:
  #1 - Child class name
  #2 - Parent class name
  #3 - IsUnique
  #4 - Menu text
  #5 - Parent's property

  @b = split/`/,$b;
  $child = $b[0];
  $parent = $b[1];

  push @{$parents{$parent}}, $child;
  #print "123\n";
  $infos{$parent} = { };
  #$unique = ($child =~ /^\!/);
  $unique = ($child =~ /^\!/) || $b[2];
  #$child2 = $child;
  #$child2 =~ s/^\!//;
  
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
  
  $infos{$parent}->{'child'} = $child;
  $infos{$parent}->{'parent'} = $parent;
  $infos{$parent}->{'unique'} = $unique;
  $infos{$parent}->{'menutext'} = $menutext;
  $infos{$parent}->{'parentproperty'} = $parentproperty;
  $infos{$parent}->{'itemdesc'} = $itemdesc;

#  $child = $infos{$parent}->{'child'};
#  $parent = $infos{$parent}->{'parent'};
#  $unique = $infos{$parent}->{'unique'};
#  $menutext = $infos{$parent}->{'menutext'};
#  $parentproperty = $infos{$parent}->{'parentproperty'};
#  $itemdesc = $infos{$parent}->{'itemdesc'};

  $out .= "\t\tprivate void Add${itemdesc}To${parent}_Click(object sender, EventArgs e)\n";
  $out .= "\t\t{\n\t\t\tTreeNode tn;\n\n\t\t\ttn = treeView1.SelectedNode;\n\n";
  $out .= "\t\t\tif (tn != null)\n\t\t\t{\n\t\t\t\t";
  $out .= "if (!(CalcNodeType(tn) == NodeType.$parent))\n\t\t\t\t{\n";
  $out .= "\t\t\t\t\tDebug.Fail(\"Selected node's tag is not a $parent object\");\n";
  $out .= "\t\t\t\t}\n\t\t\t\telse\n\t\t\t\t{\n\t\t\t\t\t";
  $out .= "MetaphysicsIndustries.Build.$child child;\n";
  $out .= "\t\t\t\t\tchild = new MetaphysicsIndustries.Build.${child}();\n";
  if ($unique)
  {
    $out .= "\t\t\t\t\t(tn.Tag as ${parent}Wrapper).$parent.${parentproperty} = child;\n";
    $out .= "\n";
#    $out .= "\t\t\t\t\tTreeNode tn2 = new TreeNode();\n";
#
#   $out .= "\t\t\t\t\ttn2.Tag = child;\n";
#    $out .= "\t\t\t\t\tNodeTags[child] = tn2;\n";
#    $out .= "\t\t\t\t\ttn2.Text = ";
#    if ($child eq 'StaticConstructor')
#    {
#      $out .= "\"static \" + child.Parent$parent.Name + \"()\"";
#    }
#    elsif ($child eq 'Destructor')
#    {
#      $out .= "\"~\" + child.Parent$parent.Name + \"()\"";
#    }
#    else
#
#  {
#      $out .= "child.Name";#"$child";
#    }
#    $out .= ";\n";
  }
  else
  {
    if ($child ne 'Constructor')
    {
      $out .= "\t\t\t\t\tchild.Name = \"Unnamed${child}\";\n";
    }
    $out .= "\t\t\t\t\t(tn.Tag as ${parent}Wrapper).$parent.";
    $out .= $parentproperty;#build::build_pluralize(($child eq 'Class')?('Interface'):($child));
    $out .= ".Add(child);\n";
    $out .= "\n";
#    $out .= "\t\t\t\t\tTreeNode tn2 = new TreeNode();\n";
#    $out .= "\t\t\t\t\ttn2.Tag = child;\n";
#    $out .= "\t\t\t\t\tNodeTags[child] = tn2;\n";
#
#   $out .= "\t\t\t\t\ttn2.Text = ";
#    if ($child eq 'Constructor')
#    {
#      $out .= "child.Parent$parent.Name + \"()\"";
#    }
#    else
#    {
#      $out .= "child.Name";
#    }
#    $out .= ";\n";
  }
#  $out .= "\t\t\t\t\tif (NodeImageIndex.ContainsKey(NodeType.${child}))\n";
#  $out .= "\t\t\t\t\t{\n";
#  $out .= "\t\t\t\t\t\ttn2.ImageIndex = NodeImageIndex[NodeType.${child}];\n";
#  $out .= "\t\t\t\t\t\ttn2.SelectedImageIndex = NodeImageIndex[NodeType.${child}];\n";
#  $out .= "\t\t\t\t\t}\n";
#  if ($child eq 'Class' or $child eq 'Interface')
#  {
#    $out .= "\n";
#    $out .= "\t\t\t\t\tTreeNode tn3;\n\n";
#
#    if ($child eq 'Class')
#    {
#      $out .= "\t\t\t\t\ttn3 = new TreeNode();\n";
#      $out .= "\t\t\t\t\ttn3.Tag = child.Source;\n";
#      $out .= "\t\t\t\t\tNodeTags[child.Source] = tn3;\n";
#      $out .= "\t\t\t\t\ttn3.Text = child.Source.Filename;\n";
#      $out .= "\t\t\t\t\tif (NodeImageIndex.ContainsKey(NodeType.SourceFile))\n";
#      $out .= "\t\t\t\t\t{\n";
#      $out .= "\t\t\t\t\t\ttn3.ImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
#      $out .= "\t\t\t\t\t\ttn3.SelectedImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
#      $out .= "\t\t\t\t\t}\n";
#      $out .= "\t\t\t\t\ttn2.Nodes.Add(tn3);\n\n";
#    }
#
#    $out .= "\t\t\t\t\ttn3 = new TreeNode();\n";
#    $out .= "\t\t\t\t\ttn3.Tag = child.Header;\n";
#    $out .= "\t\t\t\t\tNodeTags[child.Header] = tn3;\n";
#    $out .= "\t\t\t\t\ttn3.Text = child.Header.Filename;\n";
#    $out .= "\t\t\t\t\tif (NodeImageIndex.ContainsKey(NodeType.HeaderFile))\n";
#    $out .= "\t\t\t\t\t{\n";
#    $out .= "\t\t\t\t\t\ttn3.ImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
#    $out .= "\t\t\t\t\t\ttn3.SelectedImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
#    $out .= "\t\t\t\t\t}\n";
#    $out .= "\t\t\t\t\ttn2.Nodes.Add(tn3);\n";
#    $out .= "\n";
#    $out .= "\t\t\t\t\ttn2.Expand();\n";
#    $out .= "\t\t\t\t\tSortNodes(tn2);\n";
#    $out .= "\n";
#
#  }
  $out .= "\t\t\t\t\tTreeNode tn2 = Generate${child}Node(child);\n";
  $out .= "\t\t\t\t\ttn.Nodes.Add(tn2);\n\t\t\t\t\ttn.Expand();\n";
  $out .= "\t\t\t\t\tSortNodes(tn);\n";
  $out .= "\t\t\t\t}\n\t\t\t}\n\t\t}\n\n";

}
$out .= "    }\n";
$out .= "}\n";
$out .= "\n\n";

#print $out;

open FILE, ">$outfile";
print FILE $out;
close FILE;


