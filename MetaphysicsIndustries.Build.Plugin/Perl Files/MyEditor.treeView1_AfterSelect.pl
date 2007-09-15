# ..\..\Perl files\MyEditor.Menus.pl.txt

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

$datafile = "..\\..\\Perl files\\MyEditor.Menus.pl.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\MyEditor.treeView1_AfterSelect.cs";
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
  #0 - Parent class name
  #1 - Child class name
  #3 - IsUnique
  #4 - Menu text
  #5 - Parent's property

  @b = split/`/,$b;
  $parent = $b[0] || next;
  $child = $b[1] || next;

  $unique = ($child =~ /^\!/) || $b[2];
  
  $menutext = $b[3] || $child;
  if ((!(defined $menutext)) || length $menutext < 0)
  {
	$menutext = $child;
  }
  
  $parentproperty = $b[4] || ( $unique ? $child : build::build_pluralize($child) );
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
  
  $itemdesc = $b[5] || $child;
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

$out = '';
$out .= "//\n";
$out .= "// MyEditor.treeView1_AfterSelect.cs\n";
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
$out .= "using Microsoft.VisualStudio.Shell;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.Plugin\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class MyEditor : UserControl//RichTextBox\n";
$out .= "    {\n";
$out .= "        void treeView1_AfterSelect(object sender, TreeViewEventArgs e)\n";
$out .= "        {\n";
$out .= "            NodeType nt;\n";
$out .= "            //nt = this.CalcNodeType(treeView1.SelectedNode);\n";
$out .= "\n";
$out .= "            if (treeView1.SelectedNode.Tag is NamespaceWrapper \&\& (treeView1.SelectedNode.Tag as NamespaceWrapper).Namespace.ParentNamespace == null)\n";
$out .= "            {\n";
$out .= "                treeView1.LabelEdit = false;\n";
$out .= "            }\n";
$out .= "            else\n";
$out .= "            {\n";
$out .= "                treeView1.LabelEdit = true;\n";
$out .= "            }\n";
$out .= "\n";
$out .= "            switch (nt)\n";
$out .= "            {\n";

for $parent (keys %infos)
{
  $out .= "                case NodeType.$parent:\n";
  $out .= "                    this.ContextMenuStrip = this.${parent}Menu;\n";
  $out .= "                    break;\n";
  $out .= "\n";
}

$out .= "                default:\n";
$out .= "                    this.ContextMenuStrip = null;\n";
$out .= "                    break;\n";
$out .= "            }\n";
$out .= "\n";
$out .= "            // update property browser\n";
$out .= "            UpdatePropertyBrowser();\n";
$out .= "        }\n";
$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;


