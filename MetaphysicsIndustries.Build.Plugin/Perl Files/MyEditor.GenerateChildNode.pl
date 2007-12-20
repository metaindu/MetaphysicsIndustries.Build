# ..\..\Perl files\AddNodeToNodeInfo.txt
#NodeTypes.txt

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\AddNodeToNodeInfo.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\MyEditor.GenerateChildNode.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

$mibuild = "MetaphysicsIndustries.Build";
#print "!@#$\n";
#$xxx = '';


#%infos = ();
#for $b (@a)
#{
#  next if $b =~ /^\s*\#/;
#
#  #list indexes:
#  #1 - Child class name
#  #2 - Parent class name
#  #3 - IsUnique
#  #4 - Menu text
#  #5 - Parent's property
#
#  @b = split/`/,$b;
#  $child = $b[0];
#  $parent = $b[1];
#
#  $unique = ($child =~ /^\!/) || $b[2];
#  
#  $menutext = $b[3];
#  if ((!(defined $menutext)) || length $menutext < 0)
#  {
#	$menutext = $child;
#  }
#  
#  $parentproperty = $b[4];
#  if ((!(defined $parentproperty)) || length $parentproperty < 0)
#  {
#    if ($unique)
#    {
#      $parentproperty = $child;
#    }
#    else
#    {
#      $parentproperty = build::build_pluralize(($child eq 'Class')?('Interface'):($child));
#    }
#  }
#  
#  $itemdesc = $b[5];
#  if ((!(defined $itemdesc)) || length $itemdesc < 0)
#  {
#    $itemdesc = $child;
#  }
#
#  $x = { };
#  $x->{'child'} = $child;
#  $x->{'parent'} = $parent;
#  $x->{'unique'} = $unique;
#  $x->{'menutext'} = $menutext;
#  $x->{'parentproperty'} = $parentproperty;
#  $x->{'itemdesc'} = $itemdesc;
#  push @{$infos{$parent}}, $x;
#}

$out = '';

$out .= "//\n";
$out .= "// MyEditor.GenerateChildNode.cs\n";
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

my %types = ();
for $b (@a)
{
  next if $b =~ /^\s*$/;
  next if $b =~ /^\s*\#/; 
  
  my $c = $b;
  $c =~ s/\`.*//g;
  $types{$c} = 1;
}

my @types = keys %types;

for $b (@types)
{
  next if $b =~ /^\s*$/;
  next if $b =~ /^\s*\#/; 
  
  #$b =~ /(\w)/;
  #$p = lc($1);
  ($p) = build::buildfunction_generateparameternames($b);
  
  $out .= "\t\tpublic TreeNode Generate${b}Node(${mibuild}.$b $p)\n";
  $out .= "\t\t{\n";
  $out .= "\t\t\tTreeNode\tnode;\n";
  $out .= "\n";
  $out .= "\t\t\tif ($p == null) { throw new ArgumentNullException(\"$p\"); }\n";
  $out .= "\n";
  $out .= "\t\t\tnode = new TreeNode();\n";
  #$out .= "\t\t\tnode.Tag = new ${b}Wrapper($p);\n";
  $out .= "\t\t\t(new ${b}Wrapper($p)).Node = node;\n";
  $out .= "\t\t\tNodeTags[$p] = node;\n";

  $out .= "\t\t\tnode.Text = ";
  if ($b eq 'StaticConstructor')
  {
    $out .= "\"static \" + $p.ParentClass.Name + \"()\"";
  }
  elsif ($b eq 'Destructor')
  {
    $out .= "\"~\" + $p.ParentClass.Name + \"()\"";
  }
  elsif ($b eq 'Constructor')
  {
    $out .= "$p.ParentClass.Name + \"()\"";
  }
  elsif ($b !~ /^(?:Automator|BaseClassInheritance|CodeFile|CodeRegion|HeaderFile|HeaderInclude|IType|InterfaceInheritance|Interlinking|Interrelation|RefClassType|SourceFile|Statement|ValueClassType)$/)
  {
    $out .= "$p.Name";
  }
  else
  {
    $out .= "\"\"";
  }
  $out .= ";\n";
  
  $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.${b}))\n";
  $out .= "\t\t\t{\n";
  $out .= "\t\t\t\tnode.ImageIndex = NodeImageIndex[NodeType.${b}];\n";
  $out .= "\t\t\t\tnode.SelectedImageIndex = NodeImageIndex[NodeType.${b}];\n";
  $out .= "\t\t\t}\n";
  $out .= "\t\t\telse\n";
  $out .= "\t\t\t{\n";
  $out .= "\t\t\t\tnode.ImageIndex = NodeImageIndex[NodeType.Unknown];\n";
  $out .= "\t\t\t\tnode.SelectedImageIndex = NodeImageIndex[NodeType.Unknown];\n";
  $out .= "\t\t\t}\n";
  
  if (($b eq 'Class' or $b eq 'Interface') and 0)
  {
    $out .= "\n";
    $out .= "\t\t\tTreeNode node2;\n\n";
    if ($b eq 'Class')
    {
      $out .= "\t\t\tnode2 = new TreeNode();\n";
      $out .= "\t\t\tnode2.Tag = $p.Source;\n";
      $out .= "\t\t\tNodeTags[$p.Source] = node2;\n";
      $out .= "\t\t\tnode2.Text = $p.Source.Filename;\n";
      $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.SourceFile))\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\tnode2.ImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
      $out .= "\t\t\t\tnode2.SelectedImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
      $out .= "\t\t\t}\n";
      $out .= "\t\t\tnode.Nodes.Add(node2);\n\n";
    }
    $out .= "\t\t\tnode2 = new TreeNode();\n";
    $out .= "\t\t\tnode2.Tag = $p.Header;\n";
    $out .= "\t\t\tNodeTags[$p.Header] = node2;\n";
    $out .= "\t\t\tnode2.Text = $p.Header.Filename;\n";
    $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.HeaderFile))\n";
    $out .= "\t\t\t{\n";
    $out .= "\t\t\t\tnode2.ImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
    $out .= "\t\t\t\tnode2.SelectedImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
    $out .= "\t\t\t}\n";
    $out .= "\t\t\tnode.Nodes.Add(node2);\n";
    $out .= "\n";
    $out .= "\t\t\tnode.Expand();\n";
    $out .= "\t\t\tSortNodes(node);\n";
  }

  $out .= "\n";
  $out .= "\t\t\treturn node;\n";
  $out .= "\t\t}\n";
  $out .= "\n";
}


$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;

