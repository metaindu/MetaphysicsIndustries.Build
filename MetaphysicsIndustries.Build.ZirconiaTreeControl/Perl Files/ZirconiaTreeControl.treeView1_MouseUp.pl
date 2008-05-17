# ..\..\Perl files\AddNodeToNodeInfo.txt

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

$datafile = "..\\..\\Perl files\\AddNodeToNodeInfo.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\ZirconiaTreeControl.treeView1_MouseUp.cs";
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

  $infos{$parent} = { };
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
  
  $infos{$parent}->{$child}->{'child'} = $child;
  $infos{$parent}->{$child}->{'parent'} = $parent;
  $infos{$parent}->{$child}->{'unique'} = $unique;
  $infos{$parent}->{$child}->{'menutext'} = $menutext;
  $infos{$parent}->{$child}->{'parentproperty'} = $parentproperty;
  $infos{$parent}->{$child}->{'itemdesc'} = $itemdesc;
}
$out = '';

$out .= "//\n";
$out .= "// ZirconiaTreeControl.treeView1_MouseUp.cs\n";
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
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class ZirconiaTreeControl : UserControl//RichTextBox\n";
$out .= "    {\n";
$out .= "\n";
$out .= "        void treeView1_MouseUp(object sender, MouseEventArgs e)\n";
$out .= "        {\n";
$out .= "            if ((e.Button | MouseButtons.Right) == MouseButtons.Right \&\& treeView1.SelectedNode != null)\n";
$out .= "            {\n";
$out .= "                //NodeType nt;\n";
$out .= "                //nt = CalcNodeType(treeView1.SelectedNode);\n";
$out .= "                //switch (nt)\n";
$out .= "                //{\n";

for $parent (keys %infos)
{
  $out .= "\t\t\t\t\t//case NodeType.$parent:\n";
  $out .= "\t\t\t\t\t\t//Update${parent}Menu();\n";
  $out .= "\t\t\t\t\t\t//break;\n";
  $out .= "\n";
}

$out .= "                //}\n";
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


